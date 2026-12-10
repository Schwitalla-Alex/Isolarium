using CommunityToolkit.Mvvm.ComponentModel;
using Isolarium.App.Resources;
using Isolarium.Core.Support;

namespace Isolarium.App.Features.Help.ViewModels;

/// <summary>Ansicht des Spendendialogs.</summary>
public enum SupportStep
{
    /// <summary>Auswahl der Spendenwege als Kacheln.</summary>
    Choose,

    /// <summary>Bankverbindung zum Abschreiben bzw. Kopieren.</summary>
    BankTransfer
}

/// <summary>Kachel eines Spendenwegs; <see cref="IsSelected"/> folgt der Auswahl im Dialog.</summary>
public sealed partial class DonationTile(DonationMethod method) : ObservableObject
{
    public DonationMethod Method { get; } = method;

    /// <summary>Symbol aus Segoe Fluent Icons (Emoji erscheinen in WPF nur einfarbig).</summary>
    public string Glyph => Method switch
    {
        DonationMethod.PayPal => "\uE719",
        DonationMethod.KoFi => "\uEC32",
        DonationMethod.BankTransfer => "\uE825",
        _ => "\uE8C7"
    };

    public string Name => Method switch
    {
        DonationMethod.PayPal => AppStrings.Support_Method_PayPal,
        DonationMethod.KoFi => AppStrings.Support_Method_KoFi,
        DonationMethod.BankTransfer => AppStrings.Support_Method_Bank,
        _ => AppStrings.Support_Method_Card
    };

    public string Hint => Method switch
    {
        DonationMethod.PayPal => AppStrings.Support_Method_PayPalHint,
        DonationMethod.KoFi => AppStrings.Support_Method_KoFiHint,
        DonationMethod.BankTransfer => AppStrings.Support_Method_BankHint,
        _ => AppStrings.Support_Method_ProviderHint
    };

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    /// <summary>
    /// Name für Screenreader: Das ItemsControl meldet jeden Eintrag über <see cref="object.ToString"/> – ohne diese
    /// Überschreibung las die Sprachausgabe den Klassennamen vor.
    /// </summary>
    public override string ToString() => Name;
}

/// <summary>
/// Dialog „Isolarium unterstützen“ ohne UI (übernommen aus StudyScope): Kacheln der verfügbaren Spendenwege
/// (<see cref="DonationOptions"/>), Auswahl mit Tastatur wie eine Optionsgruppe und „Weiter“. Link-Spendenwege öffnen den
/// Browser (nur https), die Überweisung zeigt die Bankverbindung an. Zahlungsdaten werden nie verarbeitet.
/// </summary>
public sealed partial class SupportViewModel : ObservableObject
{
    private readonly IExternalLinkOpener _linkOpener;

    public SupportViewModel(DonationOptions options, IExternalLinkOpener linkOpener)
    {
        Options = options;
        _linkOpener = linkOpener;
        Tiles = options.Methods.Select(m => new DonationTile(m)).ToList();
        // Auswahl auch über die Kachel selbst (Bildschirmleser, Leertaste): Häkchen an der Kachel → Auswahl im Dialog
        foreach (var tile in Tiles)
            tile.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(DonationTile.IsSelected) && tile.IsSelected)
                    Select(tile.Method);
            };
        if (options.Methods.Count > 0)
            SetSelected(options.Methods[0]);
    }

    public DonationOptions Options { get; }

    /// <summary>Spendenwege in fester Reihenfolge (PayPal | Ko-fi, Überweisung | Karte).</summary>
    public IReadOnlyList<DonationMethod> Methods => Options.Methods;

    public IReadOnlyList<DonationTile> Tiles { get; }

    public BankTransferDetails? Bank => Options.BankTransfer;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanContinue))]
    public partial DonationMethod? Selected { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsChoosing), nameof(IsShowingBank))]
    public partial SupportStep Step { get; private set; } = SupportStep.Choose;

    public bool IsChoosing => Step == SupportStep.Choose;

    public bool IsShowingBank => Step == SupportStep.BankTransfer;

    /// <summary>Der Browser ließ sich nicht öffnen; die Oberfläche zeigt die Adresse zum Kopieren.</summary>
    [ObservableProperty]
    public partial bool OpenFailed { get; private set; }

    /// <summary>Adresse, die zuletzt nicht geöffnet werden konnte.</summary>
    [ObservableProperty]
    public partial string FailedUrl { get; private set; } = string.Empty;

    /// <summary>Feld, das zuletzt kopiert wurde („holder“, „iban“, „reference“); null = keins.</summary>
    [ObservableProperty]
    public partial string? CopiedField { get; private set; }

    [ObservableProperty]
    public partial bool CopyFailed { get; private set; }

    public bool CanContinue => Selected != null;

    public void Select(DonationMethod method)
    {
        // Gleiche Kachel erneut (z. B. Klick nach Enter): Hinweis „Browser nicht geöffnet“ bleibt stehen
        if (!Methods.Contains(method) || Selected == method) return;
        SetSelected(method);
        OpenFailed = false;
    }

    /// <summary>
    /// Taste in der Kachelgruppe („Right“, „Left“, „Up“, „Down“, „Home“, „End“ – Namen von <c>System.Windows.Input.Key</c>).
    /// Bei Rechts-nach-links tauscht die Oberfläche Links und Rechts vorher. Liefert true, wenn behandelt.
    /// </summary>
    public bool HandleKey(string key)
    {
        if (Methods.Count == 0) return false;
        var index = Selected is { } s ? Methods.ToList().IndexOf(s) : 0;
        int? target = key switch
        {
            "Right" or "Down" => (index + 1) % Methods.Count,
            "Left" or "Up" => (index - 1 + Methods.Count) % Methods.Count,
            "Home" => 0,
            "End" => Methods.Count - 1,
            _ => null
        };
        if (target is not { } t) return false;
        Select(Methods[t]);
        return true;
    }

    /// <summary>„Weiter“: Link öffnen bzw. zur Bankverbindung wechseln.</summary>
    public void Continue()
    {
        if (Selected is not { } method) return;
        if (method == DonationMethod.BankTransfer)
        {
            OpenFailed = false;
            CopiedField = null;
            CopyFailed = false;
            Step = SupportStep.BankTransfer;
            return;
        }

        var url = Options.UrlFor(method);
        OpenFailed = url.Length == 0 || !_linkOpener.OpenUrl(url);
        FailedUrl = OpenFailed ? url : string.Empty;
    }

    /// <summary>Zurück zur Auswahl.</summary>
    public void Back()
    {
        Step = SupportStep.Choose;
        OpenFailed = false;
    }

    /// <summary>Ergebnis eines Kopierversuchs: „Kopiert ✓“ am Feld bzw. Hinweis zum selbst Kopieren.</summary>
    public void ReportCopy(string field, bool succeeded)
    {
        CopiedField = succeeded ? field : null;
        CopyFailed = !succeeded;
    }

    private void SetSelected(DonationMethod method)
    {
        Selected = method;
        foreach (var tile in Tiles)
            tile.IsSelected = tile.Method == method;
    }
}
