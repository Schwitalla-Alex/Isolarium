using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using Isolarium.Core;

namespace Isolarium.App.Services;

/// <summary>
/// Screenshot-Modus (<c>--screenshot</c>): maskiert Benutzer-, Domänen-, Rechner- und Servernamen an jeder Stelle der
/// Oberfläche – Details, Tabellen, Tooltips, Dialoge, Fehlermeldungen, Fenstertitel, Pfadfelder. Statt jede Quelle im
/// ViewModel zu behandeln (eine vergessene Stelle fiele erst auf dem veröffentlichten Bild auf), setzt die Maskierung
/// dort an, wo Text gezeichnet wird: <see cref="TextBlock"/> (auch Inhalte von Knöpfen, Tooltips und Tabellenzellen),
/// <see cref="Run"/>, <see cref="TextBox"/> und Fenstertitel.
/// <para>
/// Angezeigte Texte werden mit <c>SetCurrentValue</c> ersetzt (die Bindung bleibt, jede neue Änderung wird wieder
/// maskiert). Bei Eingabefeldern mit Rückschreiben ins ViewModel ersetzt ein Konverter die Bindung: Er maskiert beim
/// Anzeigen und gibt beim Zurückschreiben den echten Wert zurück – ins ViewModel gelangt nie ein maskierter Pfad.
/// </para>
/// Fenster mit <see cref="ExcludeProperty"/> (Über Isolarium, Unterstützen) zeigen absichtlich die öffentlichen Angaben
/// des Entwicklers und bleiben unverändert.
/// </summary>
public static class ScreenshotMasking
{
    private static DisplayIdentity? _identity;

    /// <summary>Ist der Screenshot-Modus aktiv?</summary>
    public static bool IsEnabled => _identity is { UsePlaceholders: true };

    /// <summary>Fenster (und ihr Inhalt), die nicht maskiert werden: öffentliche Angaben des Entwicklers.</summary>
    public static readonly DependencyProperty ExcludeProperty = DependencyProperty.RegisterAttached(
        "Exclude", typeof(bool), typeof(ScreenshotMasking), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

    public static bool GetExclude(DependencyObject element) => (bool)element.GetValue(ExcludeProperty);
    public static void SetExclude(DependencyObject element, bool value) => element.SetValue(ExcludeProperty, value);

    private static readonly DependencyProperty AttachedProperty = DependencyProperty.RegisterAttached(
        "Attached", typeof(bool), typeof(ScreenshotMasking), new PropertyMetadata(false));

    private static readonly DependencyPropertyDescriptor TextBlockText = DependencyPropertyDescriptor.FromProperty(TextBlock.TextProperty, typeof(TextBlock));
    private static readonly DependencyPropertyDescriptor RunText = DependencyPropertyDescriptor.FromProperty(Run.TextProperty, typeof(Run));
    private static readonly DependencyPropertyDescriptor TextBoxText = DependencyPropertyDescriptor.FromProperty(TextBox.TextProperty, typeof(TextBox));
    private static readonly DependencyPropertyDescriptor WindowTitle = DependencyPropertyDescriptor.FromProperty(Window.TitleProperty, typeof(Window));
    private static readonly DependencyPropertyDescriptor AutomationName = DependencyPropertyDescriptor.FromProperty(AutomationProperties.NameProperty, typeof(FrameworkElement));

    /// <summary>Beim Start einmal aufrufen; ohne Screenshot-Modus geschieht nichts.</summary>
    public static void Enable(DisplayIdentity identity)
    {
        if (!identity.UsePlaceholders || _identity is not null)
            return;
        _identity = identity;
        foreach (var type in new[] { typeof(TextBlock), typeof(TextBox), typeof(Window) })
            EventManager.RegisterClassHandler(type, FrameworkElement.LoadedEvent, new RoutedEventHandler((s, _) => Attach((DependencyObject)s)), true);
    }

    /// <summary>Für Texte außerhalb von WPF (Win32-Meldungsfenster): maskiert im Screenshot-Modus, sonst unverändert.</summary>
    public static string MaskText(string? text) => _identity?.Mask(text) ?? text ?? "";

    /// <summary>Maskiert ein Element und hält es maskiert (für Tests auch ohne Fenster aufrufbar).</summary>
    internal static void Attach(DependencyObject element, DisplayIdentity? identity = null)
    {
        identity ??= _identity;
        if (identity is not { UsePlaceholders: true } || GetExclude(element) || (bool)element.GetValue(AttachedProperty))
            return;
        element.SetValue(AttachedProperty, true);

        // Namen für Bildschirmleser und UI Automation (z. B. „Schreibzugriff für C:\Users\…“): nur, wo einer gesetzt ist
        if (element is FrameworkElement
            && DependencyPropertyHelper.GetValueSource(element, AutomationProperties.NameProperty).BaseValueSource != BaseValueSource.Default)
            Keep(element, AutomationProperties.NameProperty, AutomationName, identity);

        switch (element)
        {
            case TextBox box:
                AttachTextBox(box, identity);
                break;
            case TextBlock block:
                // Text gebunden oder gesetzt → Text maskieren; Inhalt aus einzelnen Runs (fett/normal gemischt) → jede Run,
                // damit die Formatierung erhalten bleibt.
                if (block.ReadLocalValue(TextBlock.TextProperty) != DependencyProperty.UnsetValue)
                    Keep(block, TextBlock.TextProperty, TextBlockText, identity);
                else
                    foreach (var run in Runs(block.Inlines).ToList())
                        Keep(run, Run.TextProperty, RunText, identity);
                break;
            case Window window:
                Keep(window, Window.TitleProperty, WindowTitle, identity);
                // Elemente in beim Laden ausgeblendeten Bereichen (Visibility=Collapsed) bekommen kein Loaded – auch nicht,
                // wenn sie später erscheinen. Deshalb das ganze Fenster einmal durchgehen.
                foreach (var child in Descendants(window))
                    Attach(child, identity);
                // Loaded erreicht nicht jedes später erzeugte Element (WPF verteilt es nur in Teilbäume mit eigenem
                // Loaded-Handler – so blieben die Freigaben im Detailbereich unmaskiert). Nach jedem Layoutdurchgang, also
                // vor dem Zeichnen, deshalb neue Elemente nachziehen; schon bearbeitete kehren sofort zurück.
                window.LayoutUpdated += (_, _) =>
                {
                    foreach (var child in Descendants(window))
                        Attach(child, identity);
                };
                break;
        }
    }

    /// <summary>Alle Elemente unter <paramref name="root"/>, im logischen und im visuellen Baum.</summary>
    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        var seen = new HashSet<DependencyObject> { root };
        var pending = new Stack<DependencyObject>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            var children = LogicalTreeHelper.GetChildren(current).OfType<DependencyObject>();
            if (current is System.Windows.Media.Visual or System.Windows.Media.Media3D.Visual3D)
                children = children.Concat(Enumerable.Range(0, System.Windows.Media.VisualTreeHelper.GetChildrenCount(current))
                    .Select(i => System.Windows.Media.VisualTreeHelper.GetChild(current, i)));
            foreach (var child in children)
            {
                if (!seen.Add(child))
                    continue;
                yield return child;
                pending.Push(child);
            }
        }
    }

    /// <summary>Ersetzt den Wert jetzt und nach jeder Änderung durch die maskierte Fassung.</summary>
    private static void Keep(DependencyObject target, DependencyProperty property, DependencyPropertyDescriptor descriptor, DisplayIdentity identity)
    {
        void Apply()
        {
            if (target.GetValue(property) is string text && identity.Mask(text) is var masked && masked != text)
                target.SetCurrentValue(property, masked);
        }
        Apply();
        descriptor.AddValueChanged(target, (_, _) => Apply());
    }

    private static void AttachTextBox(TextBox box, DisplayIdentity identity)
    {
        var expression = BindingOperations.GetBindingExpression(box, TextBox.TextProperty);
        var binding = expression?.ParentBinding;
        var writesBack = binding is not null && binding.Mode is BindingMode.TwoWay or BindingMode.OneWayToSource or BindingMode.Default;
        if (!writesBack)
        {
            Keep(box, TextBox.TextProperty, TextBoxText, identity);
            return;
        }

        // Bindung mit Rückschreiben: gleiche Bindung, aber mit maskierendem Konverter davor.
        var masked = new Binding
        {
            Path = binding!.Path,
            Mode = binding.Mode,
            UpdateSourceTrigger = binding.UpdateSourceTrigger,
            Delay = binding.Delay,
            ValidatesOnDataErrors = binding.ValidatesOnDataErrors,
            ValidatesOnNotifyDataErrors = binding.ValidatesOnNotifyDataErrors,
            ValidatesOnExceptions = binding.ValidatesOnExceptions,
            NotifyOnValidationError = binding.NotifyOnValidationError,
            StringFormat = binding.StringFormat,
            TargetNullValue = binding.TargetNullValue,
            FallbackValue = binding.FallbackValue,
            Converter = new MaskingConverter(identity, binding.Converter),
            ConverterParameter = binding.ConverterParameter,
            ConverterCulture = binding.ConverterCulture,
        };
        if (binding.ElementName is not null) masked.ElementName = binding.ElementName;
        else if (binding.RelativeSource is not null) masked.RelativeSource = binding.RelativeSource;
        else if (binding.Source is not null) masked.Source = binding.Source;
        foreach (var rule in binding.ValidationRules)
            masked.ValidationRules.Add(rule);
        box.SetBinding(TextBox.TextProperty, masked);
    }

    private static IEnumerable<Run> Runs(InlineCollection inlines)
    {
        foreach (var inline in inlines)
        {
            if (inline is Run run)
                yield return run;
            else if (inline is Span span)
                foreach (var inner in Runs(span.Inlines))
                    yield return inner;
        }
    }

    /// <summary>
    /// Maskiert beim Anzeigen. Zurück ins ViewModel geht der echte Wert: unverändert stehen gelassen der letzte echte
    /// Wert, sonst die Eingabe mit wieder eingesetztem Profilpfad.
    /// </summary>
    internal sealed class MaskingConverter(DisplayIdentity identity, IValueConverter? inner) : IValueConverter
    {
        private object? _lastSource;
        private string _lastShown = "";

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            _lastSource = value;
            var shown = inner is null ? value : inner.Convert(value, targetType, parameter, culture);
            _lastShown = identity.Mask(shown?.ToString());
            return _lastShown;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var text = value as string ?? "";
            if (text == _lastShown)
                return _lastSource;
            var real = identity.UnmaskPath(text);
            return inner is null ? real : inner.ConvertBack(real, targetType, parameter, culture);
        }
    }
}
