using System.ComponentModel;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using Isolarium.App.Services;
using Isolarium.Core;
using Isolarium.Tests.Localization;

namespace Isolarium.Tests.Core;

/// <summary>
/// Screenshot-Modus: Benutzer, Domäne, Rechner, Server und Profilpfad erscheinen nirgends in der Oberfläche. Alle Werte
/// sind erfunden; die Tests lesen nie die echten Angaben dieses Rechners.
/// </summary>
public class ScreenshotMaskingTests
{
    private static readonly IdentityFacts Facts = new("mmuster", "FIRMA", "firma.local", "WS-0815", @"C:\Users\mmuster.FIRMA");

    private static DisplayIdentity Screenshot() => new(true, Facts);

    private static string Mask(string text)
    {
        using var _ = new CultureScope("de-DE");
        return Screenshot().Mask(text);
    }

    // ---------------------------------------------------------------- Maskierer

    [Theory]
    [InlineData(@"C:\Users\mmuster.FIRMA\AppData\Local\Temp\TEST-VMs\TEST-1", @"C:\Users\Benutzer\AppData\Local\Temp\TEST-VMs\TEST-1")]
    [InlineData(@"c:\users\MMUSTER.firma\Desktop", @"C:\Users\Benutzer\Desktop")]
    [InlineData(@"C:\Users\mmuster.FIRMA", @"C:\Users\Benutzer")]
    [InlineData(@"„C:\Users\mmuster.FIRMA\x.vdi“ wurde nicht gefunden.", @"„C:\Users\Benutzer\x.vdi“ wurde nicht gefunden.")]
    [InlineData(@"Angemeldet als FIRMA\mmuster", "Angemeldet als Benutzer")]
    [InlineData(@"Zugriff für firma.local\mmuster verweigert", "Zugriff für Benutzer verweigert")]
    [InlineData("Ordner mmuster.FIRMA", "Ordner Benutzer")]
    [InlineData("Benutzer mmuster", "Benutzer Benutzer")]
    [InlineData("Domäne FIRMA, DNS firma.local", "Domäne DOMAIN, DNS DOMAIN")]
    [InlineData("Rechner WS-0815 · Aktualisiert", "Rechner PC01 · Aktualisiert")]
    [InlineData("ws-0815.firma.local", "PC01.DOMAIN")]
    [InlineData(@"\\fileserver\daten\projekte", @"\\SERVER\daten\projekte")]
    [InlineData(@"\\fs01.firma.local\home$\mmuster", @"\\SERVER\home$\Benutzer")]
    [InlineData(@"\\WS-0815\c$", @"\\SERVER\c$")]
    public void Mask_ErsetztAlleFormen(string text, string expected) => Assert.Equal(expected, Mask(text));

    [Theory]
    [InlineData(@"C:\Hyper-V\Festplatten\TEST.vhdx")]          // Pfade außerhalb des Profils bleiben
    [InlineData(@"C:\Users\Public\Documents")]
    [InlineData(@"C:\Users\WDAGUtilityAccount\Desktop\Laufwerk D")] // Konto in der Sandbox
    [InlineData(@"\\localhost\c$")]
    [InlineData(@"\\?\C:\lang\pfad")]
    [InlineData("WS-08150 und mmusterfrau und FIRMAX")]            // nur ganze Wörter
    [InlineData("")]
    public void Mask_LaesstAnderesUnveraendert(string text) => Assert.Equal(text, Mask(text));

    [Fact]
    public void Mask_IstWiederholbar() => Assert.Equal(Mask(Mask(@"C:\Users\mmuster.FIRMA\x")), Mask(@"C:\Users\mmuster.FIRMA\x"));

    [Fact]
    public void OhneScreenshotModus_BleibtAllesUnveraendert()
    {
        var real = new DisplayIdentity(false, Facts);
        Assert.Equal(@"C:\Users\mmuster.FIRMA\x FIRMA\mmuster WS-0815", real.Mask(@"C:\Users\mmuster.FIRMA\x FIRMA\mmuster WS-0815"));
        Assert.Equal(@"C:\Users\Benutzer\x", real.UnmaskPath(@"C:\Users\Benutzer\x"));
    }

    [Fact]
    public void Platzhalter_FolgtDerOberflaechensprache()
    {
        var identity = Screenshot();
        using (new CultureScope("de-DE"))
            Assert.Equal(@"C:\Users\Benutzer\x", identity.Mask(@"C:\Users\mmuster.FIRMA\x"));
        using (new CultureScope("en-US"))
            Assert.Equal(@"C:\Users\User\x", identity.Mask(@"C:\Users\mmuster.FIRMA\x"));
    }

    [Fact]
    public void LokalesKonto_DomaeneGleichRechner_WirdAlsRechnerMaskiert()
    {
        var local = new DisplayIdentity(true, new IdentityFacts("anna", "PC-ANNA", "", "PC-ANNA", @"C:\Users\anna"));
        using var _ = new CultureScope("de-DE");
        Assert.Equal(@"Benutzer auf PC01: C:\Users\Benutzer\Desktop, Benutzer",
            local.Mask(@"anna auf PC-ANNA: C:\Users\anna\Desktop, PC-ANNA\anna"));
    }

    [Theory]
    [InlineData(@"C:\Users\Benutzer\Desktop\neu", @"C:\Users\mmuster.FIRMA\Desktop\neu")]
    [InlineData(@"C:\Users\Benutzer", @"C:\Users\mmuster.FIRMA")]
    [InlineData(@"D:\VMs", @"D:\VMs")]
    [InlineData(@"C:\Users\Benutzername\x", @"C:\Users\Benutzername\x")]
    public void UnmaskPath_SetztDenEchtenProfilpfadWiederEin(string shown, string expected)
    {
        using var _ = new CultureScope("de-DE");
        Assert.Equal(expected, Screenshot().UnmaskPath(shown));
    }

    // ---------------------------------------------------------------- Oberfläche (WPF)

    private sealed class Source : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public string Path
        {
            get;
            set { field = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Path))); }
        } = "";
    }

    private static void Sta(Action action) => StaThread.Run(action);

    [Fact]
    public void TextBlock_MitBindung_BleibtBeiJederAenderungMaskiert() => Sta(() =>
    {
        var source = new Source { Path = @"C:\Users\mmuster.FIRMA\VMs\A" };
        var block = new TextBlock { DataContext = source };
        block.SetBinding(TextBlock.TextProperty, new Binding(nameof(Source.Path)));
        ScreenshotMasking.Attach(block, Screenshot());
        Assert.Equal(@"C:\Users\Benutzer\VMs\A", block.Text);

        source.Path = @"\\fileserver\daten";
        Assert.Equal(@"\\SERVER\daten", block.Text);
        Assert.NotNull(BindingOperations.GetBindingExpression(block, TextBlock.TextProperty));   // Bindung bleibt
    });

    [Fact]
    public void TextBlock_MitMehrerenRuns_BehaeltFormatierung() => Sta(() =>
    {
        var bold = new Run("FIRMA\\mmuster") { FontWeight = System.Windows.FontWeights.Bold };
        var block = new TextBlock();
        block.Inlines.Add(bold);
        block.Inlines.Add(new Run(" auf WS-0815"));
        ScreenshotMasking.Attach(block, Screenshot());
        Assert.Equal("Benutzer auf PC01", string.Concat(block.Inlines.OfType<Run>().Select(r => r.Text)));
        Assert.Same(bold, block.Inlines.FirstInline);
        Assert.Equal(System.Windows.FontWeights.Bold, ((Run)block.Inlines.FirstInline).FontWeight);
    });

    [Fact]
    public void TextBox_ZumBearbeiten_ZeigtMaskiert_UndSchreibtNieMaskiertZurueck() => Sta(() =>
    {
        var source = new Source { Path = @"C:\Users\mmuster.FIRMA\Desktop\VMs" };
        var box = new TextBox { DataContext = source };
        box.SetBinding(TextBox.TextProperty, new Binding(nameof(Source.Path)) { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        ScreenshotMasking.Attach(box, Screenshot());
        Assert.Equal(@"C:\Users\Benutzer\Desktop\VMs", box.Text);
        Assert.Equal(@"C:\Users\mmuster.FIRMA\Desktop\VMs", source.Path);

        box.Text = @"C:\Users\Benutzer\Desktop\VMs\neu";       // Eingabe im maskierten Feld
        Assert.Equal(@"C:\Users\mmuster.FIRMA\Desktop\VMs\neu", source.Path);
        Assert.Equal(@"C:\Users\Benutzer\Desktop\VMs\neu", box.Text);

        box.Text = @"D:\Anderswo";
        Assert.Equal(@"D:\Anderswo", source.Path);
    });

    [Fact]
    public void TextBox_NurAnzeige_WirdMaskiert() => Sta(() =>
    {
        var source = new Source { Path = @"C:\Users\mmuster.FIRMA\x.vdi" };
        var box = new TextBox { DataContext = source, IsReadOnly = true };
        box.SetBinding(TextBox.TextProperty, new Binding(nameof(Source.Path)) { Mode = BindingMode.OneWay });
        ScreenshotMasking.Attach(box, Screenshot());
        Assert.Equal(@"C:\Users\Benutzer\x.vdi", box.Text);
        Assert.Equal(@"C:\Users\mmuster.FIRMA\x.vdi", source.Path);
    });

    /// <summary>
    /// Elemente in einem beim Laden ausgeblendeten Bereich bekommen kein Loaded (so stand der Quellpfad im Dialog
    /// „Übernehmen“ unmaskiert da). Beim Laden des Fensters werden deshalb alle Elemente durchgegangen.
    /// </summary>
    [Fact]
    public void FeldInAnfangsAusgeblendeterKarte_WirdMitDemFensterMaskiert() => Sta(() =>
    {
        var box = new TextBox { IsReadOnly = true };
        box.SetBinding(TextBox.TextProperty, new Binding(nameof(Source.Path)) { Mode = BindingMode.OneWay });
        var card = new Border { Visibility = System.Windows.Visibility.Collapsed, Child = new StackPanel { Children = { box } } };
        var window = new System.Windows.Window
        {
            Content = card, DataContext = new Source { Path = @"C:\Users\mmuster.FIRMA\x.vdi" },
            ShowInTaskbar = false, ShowActivated = false, WindowStyle = System.Windows.WindowStyle.None, Width = 10, Height = 10, Left = -3000,
        };
        window.Show();
        try
        {
            ScreenshotMasking.Attach(window, Screenshot());   // wie beim Loaded des Fensters
            card.Visibility = System.Windows.Visibility.Visible;
            // Bindung und Loaded laufen über die Warteschlange des Dispatchers – erst abarbeiten, dann prüfen
            // (auf dem langsameren CI-Rechner war der Text sonst gelegentlich noch leer)
            window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);
            Assert.Equal(@"C:\Users\Benutzer\x.vdi", box.Text);
        }
        finally
        {
            window.Close();
        }
    });

    /// <summary>
    /// Nach dem Laden erzeugte Listeneinträge (Freigaben im Detailbereich der Sandbox) bekamen kein Loaded und blieben
    /// unmaskiert. Das Fenster zieht neue Elemente nach jedem Layoutdurchgang nach – auch Namen für UI Automation.
    /// </summary>
    [Fact]
    public void SpaeterErzeugteListeneintraege_WerdenMaskiert() => Sta(() =>
    {
        var template = new System.Windows.DataTemplate();
        var factory = new System.Windows.FrameworkElementFactory(typeof(TextBlock));
        factory.SetBinding(TextBlock.TextProperty, new Binding());
        factory.SetBinding(System.Windows.Automation.AutomationProperties.NameProperty, new Binding());
        template.VisualTree = factory;
        var list = new ItemsControl { ItemTemplate = template };
        var window = new System.Windows.Window
        {
            Content = list, ShowInTaskbar = false, ShowActivated = false, WindowStyle = System.Windows.WindowStyle.None,
            Width = 400, Height = 100, Left = -3000,
        };
        window.Show();
        try
        {
            ScreenshotMasking.Attach(window, Screenshot());
            list.ItemsSource = new[] { @"C:\Users\mmuster.FIRMA\Freigabe (nur lesen)" };
            window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);
            var block = Assert.IsType<TextBlock>(System.Windows.Media.VisualTreeHelper.GetChild(
                (System.Windows.DependencyObject)list.ItemContainerGenerator.ContainerFromIndex(0), 0));
            Assert.Equal(@"C:\Users\Benutzer\Freigabe (nur lesen)", block.Text);
            Assert.Equal(@"C:\Users\Benutzer\Freigabe (nur lesen)", System.Windows.Automation.AutomationProperties.GetName(block));
        }
        finally
        {
            window.Close();
        }
    });

    [Fact]
    public void Fenstertitel_WirdMaskiert() => Sta(() =>
    {
        var window = new System.Windows.Window { Title = @"VM auf WS-0815" };
        ScreenshotMasking.Attach(window, Screenshot());
        Assert.Equal("VM auf PC01", window.Title);
    });

    [Fact]
    public void OhneScreenshotModus_BleibtDieOberflaecheUnveraendert() => Sta(() =>
    {
        var block = new TextBlock { Text = @"C:\Users\mmuster.FIRMA" };
        ScreenshotMasking.Attach(block, new DisplayIdentity(false, Facts));
        Assert.Equal(@"C:\Users\mmuster.FIRMA", block.Text);
    });

    [Fact]
    public void AusgenommeneBereiche_BleibenUnveraendert() => Sta(() =>
    {
        var block = new TextBlock { Text = "mmuster" };
        ScreenshotMasking.SetExclude(block, true);
        ScreenshotMasking.Attach(block, Screenshot());
        Assert.Equal("mmuster", block.Text);
    });

    // ---------------------------------------------------------------- Einbindung in die App

    private static string App => Path.Combine(RepositoryRoot.Path, "src", "Isolarium.App");

    [Fact]
    public void App_SchaltetDieMaskierungBeimStartEin()
    {
        var code = File.ReadAllText(Path.Combine(App, "App.xaml.cs"));
        Assert.Contains("ScreenshotMasking.Enable(identity)", code);
    }

    /// <summary>
    /// Win32-Meldungsfenster sind kein WPF – jeder Aufruf muss den Text selbst maskieren. <c>RtlMessageBox</c> reicht den Text
    /// nur durch; geprüft werden deshalb seine Aufrufer.
    /// </summary>
    [Fact]
    public void JedesWin32Meldungsfenster_MaskiertSeinenText()
    {
        var calls = Directory.EnumerateFiles(App, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar))
            .Where(f => Path.GetFileName(f) != "RtlMessageBox.cs")
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), @"(?:\bMessageBox\.Show|RtlMessageBox\.ShowError)\((?<arg>[^,]+?)\)?[,;]").Select(m => (File: Path.GetFileName(f), Arg: m.Groups["arg"].Value)))
            .ToList();
        Assert.NotEmpty(calls);
        Assert.All(calls, c => Assert.Contains("ScreenshotMasking.MaskText(", c.Arg));
    }

    /// <summary>Nur die Fenster mit den öffentlichen Angaben des Entwicklers sind ausgenommen.</summary>
    [Fact]
    public void Ausgenommen_SindNurUeberUndUnterstuetzen()
    {
        var excluded = Directory.EnumerateFiles(App, "*.xaml", SearchOption.AllDirectories)
            .Where(f => File.ReadAllText(f).Contains("ScreenshotMasking.Exclude=\"True\""))
            .Select(Path.GetFileName).OrderBy(n => n).ToList();
        Assert.Equal(["AboutWindow.xaml", "SupportWindow.xaml"], excluded);
    }
}
