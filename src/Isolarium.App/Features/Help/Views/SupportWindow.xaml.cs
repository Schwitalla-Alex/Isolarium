using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Threading;
using Isolarium.App.Features.Help.ViewModels;
using Isolarium.App.Resources;
using Isolarium.Core.Localization;

namespace Isolarium.App.Features.Help.Views;

/// <summary>„Isolarium unterstützen ❤“: Kacheln wie eine Optionsgruppe (Pfeiltasten mit Umlauf, Pos1/Ende, Enter = Weiter).</summary>
public partial class SupportWindow : Window
{
    private readonly SupportViewModel _vm;

    public SupportWindow(SupportViewModel viewModel)
    {
        _vm = viewModel;
        InitializeComponent();
        DataContext = viewModel;
        viewModel.PropertyChanged += OnViewModelChanged;
        UpdateCopyButtons();
        Loaded += (_, _) => FocusSelectedTile();
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(SupportViewModel.CopiedField) or nameof(SupportViewModel.Step))
            UpdateCopyButtons();
    }

    private void UpdateCopyButtons()
    {
        foreach (var (button, label) in new[]
                 {
                     (CopyHolderButton, AppStrings.Support_Bank_Holder),
                     (CopyIbanButton, AppStrings.Support_Bank_Iban),
                     (CopyReferenceButton, AppStrings.Support_Bank_Reference),
                 })
        {
            button.Content = _vm.CopiedField == (string)button.Tag ? AppStrings.Support_Copied : AppStrings.Support_Copy;
            var title = Loc.Format(AppStrings.Support_CopyTitle, ("label", label));
            button.ToolTip = title;
            AutomationProperties.SetName(button, title);
        }
    }

    private void OnTileClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: DonationTile tile })
            _vm.Select(tile.Method);
    }

    private void OnTileDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: DonationTile tile })
        {
            _vm.Select(tile.Method);
            Continue();
        }
    }

    private void OnTilesKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.Modifiers != ModifierKeys.None)
            return;
        if (e.Key == Key.Enter)
        {
            Continue();
            e.Handled = true;
            return;
        }

        // Bei Rechts-nach-links ist „←“ weiter (wie TextDirection.LogicalArrowKey in StudyScope)
        var key = e.Key.ToString();
        if (FlowDirection == FlowDirection.RightToLeft)
            key = key switch { "Left" => "Right", "Right" => "Left", _ => key };
        if (_vm.HandleKey(key))
        {
            e.Handled = true;
            FocusSelectedTile();
        }
    }

    private void OnContinueClick(object sender, RoutedEventArgs e) => Continue();

    private void Continue()
    {
        _vm.Continue();
        if (_vm.IsShowingBank)
            Dispatcher.BeginInvoke(() => BackButton.Focus(), DispatcherPriority.Input);
    }

    private void OnBackClick(object sender, RoutedEventArgs e)
    {
        _vm.Back();
        FocusSelectedTile();
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();

    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string field } || _vm.Bank is not { } bank)
            return;
        var value = field switch
        {
            "holder" => bank.AccountHolder,
            "iban" => bank.IbanCompact,
            _ => bank.Reference,
        };
        _vm.ReportCopy(field, TryCopy(value));
    }

    /// <summary>Die Zwischenablage kann kurz von einem anderen Programm belegt sein – einige Male erneut versuchen.</summary>
    private static bool TryCopy(string text)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            try
            {
                Clipboard.SetText(text);
                return true;
            }
            catch (ExternalException)
            {
                Thread.Sleep(50);
            }
        }
        return false;
    }

    private void FocusSelectedTile()
    {
        Dispatcher.BeginInvoke(() =>
        {
            if (_vm.Selected is not { } method)
            {
                ContinueButton.Focus();
                return;
            }
            var tile = _vm.Tiles.First(t => t.Method == method);
            if (TileList.ItemContainerGenerator.ContainerFromItem(tile) is ContentPresenter presenter
                && VisualTreeHelperFind<ToggleButton>(presenter) is { } button)
                button.Focus();
        }, DispatcherPriority.Input);
    }

    private static T? VisualTreeHelperFind<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is T found) return found;
            if (VisualTreeHelperFind<T>(child) is { } deeper) return deeper;
        }
        return null;
    }
}
