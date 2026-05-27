using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Customer;

// ── Data classes ───────────────────────────────────────────────────────────
public class BilkaModel
{
    public string   Name          { get; init; } = "";
    public double   UsefulWidth   { get; init; }
    public double   TotalWidth    { get; init; }
    public string[] Thicknesses   { get; init; } = [];
    public double   BasePricePerMp { get; init; }
    public string   Specs => $"Lăț. utilă {UsefulWidth * 100:F0} cm";
}

public class BilkaColor
{
    public string Code { get; init; } = "";
    public string Name { get; init; } = "";
    public Color  Swatch { get; init; } = Colors.Gray;
    public string Label => $"{Code} — {Name}";
}

// ── ViewModel ──────────────────────────────────────────────────────────────
public class SheetCalculatorViewModel : BaseViewModel
{
    readonly IQuoteService _quotes;

    // ── All Bilka models ───────────────────────────────────────────────────
    public static readonly List<BilkaModel> AllModels =
    [
        new() { Name = "Clasic",         UsefulWidth = 1.120, TotalWidth = 1.200, Thicknesses = ["0.40","0.45","0.50","0.60"], BasePricePerMp = 32.0 },
        new() { Name = "Dacic",          UsefulWidth = 1.055, TotalWidth = 1.180, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 40.5 },
        new() { Name = "Dacic Modular",  UsefulWidth = 1.055, TotalWidth = 1.180, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 40.5 },
        new() { Name = "Gotic",          UsefulWidth = 1.100, TotalWidth = 1.180, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 40.5 },
        new() { Name = "Balcanic",       UsefulWidth = 1.080, TotalWidth = 1.180, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 39.5 },
        new() { Name = "Iberic",         UsefulWidth = 1.080, TotalWidth = 1.180, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 40.5 },
        new() { Name = "Britanic",       UsefulWidth = 1.135, TotalWidth = 1.210, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 38.5 },
        new() { Name = "Britanic Retro", UsefulWidth = 1.135, TotalWidth = 1.210, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 38.5 },
        new() { Name = "Hellenic",       UsefulWidth = 1.093, TotalWidth = 1.210, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 38.5 },
        new() { Name = "Adriatic",       UsefulWidth = 1.085, TotalWidth = 1.215, Thicknesses = ["0.45","0.50","0.60"],        BasePricePerMp = 38.5 },
    ];

    // ── Color palettes (sursa: Catalog Produse Bilka) ─────────────────────────

    // Nuanțe Lucioase — 14 culori
    public static readonly List<BilkaColor> LuciosColors =
    [
        new() { Code = "RAL 9002", Name = "Alb",              Swatch = Color.FromArgb("#E7E4D8") },
        new() { Code = "RAL 9006", Name = "Argintiu",          Swatch = Color.FromArgb("#A5A5A5") },
        new() { Code = "RAL 9005", Name = "Negru",             Swatch = Color.FromArgb("#0A0A0A") },
        new() { Code = "RAL 7016", Name = "Gri antracit",      Swatch = Color.FromArgb("#383E42") },
        new() { Code = "RAL 7024", Name = "Gri grafit",        Swatch = Color.FromArgb("#474B4E") },
        new() { Code = "RAL 8017", Name = "Maro ciocolatiu",   Swatch = Color.FromArgb("#44241A") },
        new() { Code = "RAL 8004", Name = "Cărămiziu",         Swatch = Color.FromArgb("#8E402A") },
        new() { Code = "RAL 8003", Name = "Alamă",             Swatch = Color.FromArgb("#6C3A2A") },
        new() { Code = "RAL 3005", Name = "Vișiniu închis",    Swatch = Color.FromArgb("#5C2129") },
        new() { Code = "RAL 3009", Name = "Roșu maroniu",      Swatch = Color.FromArgb("#6E3B2C") },
        new() { Code = "RAL 3011", Name = "Roșu",              Swatch = Color.FromArgb("#792422") },
        new() { Code = "RAL 3000", Name = "Roșu aprins",       Swatch = Color.FromArgb("#AB2524") },
        new() { Code = "RAL 6005", Name = "Verde",             Swatch = Color.FromArgb("#114232") },
        new() { Code = "RAL 5010", Name = "Albastru",          Swatch = Color.FromArgb("#1F5799") },
    ];

    // Nuanțe Mate — 10 culori
    public static readonly List<BilkaColor> MatColors =
    [
        new() { Code = "RAL 9005", Name = "Negru",             Swatch = Color.FromArgb("#0A0A0A") },
        new() { Code = "RAL 7016", Name = "Gri antracit",      Swatch = Color.FromArgb("#383E42") },
        new() { Code = "RAL 7024", Name = "Gri grafit",        Swatch = Color.FromArgb("#474B4E") },
        new() { Code = "RAL 8017", Name = "Maro ciocolatiu",   Swatch = Color.FromArgb("#44241A") },
        new() { Code = "RAL 8019", Name = "Maro închis",       Swatch = Color.FromArgb("#3D3635") },
        new() { Code = "RAL 8004", Name = "Cărămiziu",         Swatch = Color.FromArgb("#8E402A") },
        new() { Code = "RAL 3005", Name = "Vișiniu închis",    Swatch = Color.FromArgb("#5C2129") },
        new() { Code = "RAL 3009", Name = "Roșu maroniu",      Swatch = Color.FromArgb("#6E3B2C") },
        new() { Code = "RAL 6005", Name = "Verde",             Swatch = Color.FromArgb("#114232") },
        new() { Code = "RAL 6020", Name = "Verde închis",      Swatch = Color.FromArgb("#3E5B2E") },
    ];

    // Nuanțe GrandeMat — 9 culori
    public static readonly List<BilkaColor> GrandeMatColors =
    [
        new() { Code = "RAL 9005", Name = "Negru",             Swatch = Color.FromArgb("#0A0A0A") },
        new() { Code = "RAL 7024", Name = "Gri grafit",        Swatch = Color.FromArgb("#474B4E") },
        new() { Code = "RAL 7011", Name = "Gri",               Swatch = Color.FromArgb("#52595D") },
        new() { Code = "RAL 8017", Name = "Maro ciocolatiu",   Swatch = Color.FromArgb("#44241A") },
        new() { Code = "RAL 8019", Name = "Maro închis",       Swatch = Color.FromArgb("#3D3635") },
        new() { Code = "RAL 8004", Name = "Cărămiziu",         Swatch = Color.FromArgb("#8E402A") },
        new() { Code = "RAL 3005", Name = "Vișiniu închis",    Swatch = Color.FromArgb("#5C2129") },
        new() { Code = "RAL 3011", Name = "Roșu",              Swatch = Color.FromArgb("#792422") },
        new() { Code = "RAL 6005", Name = "Verde",             Swatch = Color.FromArgb("#114232") },
    ];

    // Finisaj Wood — 3 nuanțe (furnir natural, garanție 25 ani)
    public static readonly List<BilkaColor> WoodColors =
    [
        new() { Code = "WOOD-PG",  Name = "Palisander Golden",  Swatch = Color.FromArgb("#C4883A") },
        new() { Code = "WOOD-PA",  Name = "Palisander Anticato", Swatch = Color.FromArgb("#6B4226") },
        new() { Code = "WOOD-BW",  Name = "Black Wood",          Swatch = Color.FromArgb("#1A1008") },
    ];

    // Magnelis — acoperire zinc-magneziu (fără culoare RAL, aspect metalic natural)
    public static readonly List<BilkaColor> MagnelisColors =
    [
        new() { Code = "MAG-ZM",   Name = "Magnelis (metalic)",  Swatch = Color.FromArgb("#B8B8B0") },
    ];

    // ── Observable collections ─────────────────────────────────────────────
    public ObservableCollection<BilkaModel> Models      { get; } = new();
    public ObservableCollection<string>     Thicknesses { get; } = new();
    public ObservableCollection<BilkaColor> Colors      { get; } = new();

    // ── Step tracking ──────────────────────────────────────────────────────
    int _step = 1;
    public int  Step     { get => _step; set { _step = value; NotifyStep(); } }
    public bool IsStep1  => _step == 1;
    public bool IsStep2  => _step == 2;
    public bool IsStep3  => _step == 3;
    public bool ShowBack => _step > 1;

    void NotifyStep()
    {
        OnPropertyChanged(nameof(Step));
        OnPropertyChanged(nameof(IsStep1));
        OnPropertyChanged(nameof(IsStep2));
        OnPropertyChanged(nameof(IsStep3));
        OnPropertyChanged(nameof(ShowBack));
        OnPropertyChanged(nameof(CanGoNext));
    }

    // ── Step 1: Product config ─────────────────────────────────────────────
    BilkaModel? _selectedModel;
    public BilkaModel? SelectedModel
    {
        get => _selectedModel;
        set
        {
            _selectedModel = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ShowProductConfig));
            OnPropertyChanged(nameof(CanGoNext));
            // Rebuild thickness list for this model
            Thicknesses.Clear();
            if (value != null)
                foreach (var t in value.Thicknesses)
                    Thicknesses.Add(t);
            // Reset downstream selections
            Grosime  = value?.Thicknesses.Contains("0.50") == true ? "0.50" : value?.Thicknesses.LastOrDefault() ?? "";
            Finisaj  = "Lucios";
        }
    }

    public bool ShowProductConfig => _selectedModel != null;

    string _finisaj = "Lucios";
    public string Finisaj
    {
        get => _finisaj;
        set
        {
            _finisaj = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(GrandeMatDisponibil));
            OnPropertyChanged(nameof(WoodDisponibil));
            OnPropertyChanged(nameof(CanGoNext));
            // Grande Mat and Wood only available on 0.50mm — force it
            if (value == "Grande Mat" || value == "Wood") Grosime = "0.50";
            RefreshColors();
        }
    }

    string _grosime = "0.50";
    public string Grosime
    {
        get => _grosime;
        set
        {
            _grosime = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanGoNext));
            OnPropertyChanged(nameof(GrandeMatDisponibil));
            OnPropertyChanged(nameof(WoodDisponibil));
            // If Grande Mat or Wood selected and user picks non-0.50, reset finisaj
            if (value != "0.50" && (_finisaj == "Grande Mat" || _finisaj == "Wood"))
                Finisaj = "Lucios";
        }
    }

    // Grande Mat and Wood only available on 0.50mm sheets
    public bool GrandeMatDisponibil => _grosime == "0.50";
    public bool WoodDisponibil      => _grosime == "0.50";

    BilkaColor? _selectedColor;
    public BilkaColor? SelectedColor
    {
        get => _selectedColor;
        set { _selectedColor = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanGoNext)); }
    }

    void RefreshColors()
    {
        var list = _finisaj switch
        {
            "Mat"        => MatColors,
            "Grande Mat" => GrandeMatColors,
            "Wood"       => WoodColors,
            "Magnelis"   => MagnelisColors,
            _            => LuciosColors
        };
        Colors.Clear();
        foreach (var c in list) Colors.Add(c);
        // Keep selection if still in new list, otherwise clear it
        if (_selectedColor == null || !list.Any(c => c.Code == _selectedColor.Code))
            SelectedColor = null;
    }

    // ── Step 2: Dimensiuni ─────────────────────────────────────────────────
    string _nrApe = "2 ape";
    public string NrApe
    {
        get => _nrApe;
        set { _nrApe = value; OnPropertyChanged(); OnPropertyChanged(nameof(ShowLength)); }
    }

    string _latimeStreasina = "";
    public string LatimeStreasina
    {
        get => _latimeStreasina;
        set { _latimeStreasina = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanGoNext)); }
    }

    string _lungimePanta = "";
    public string LungimePanta
    {
        get => _lungimePanta;
        set { _lungimePanta = value; OnPropertyChanged(); OnPropertyChanged(nameof(CanGoNext)); }
    }

    string _lungimeCladire = "";
    public string LungimeCladire
    {
        get => _lungimeCladire;
        set { _lungimeCladire = value; OnPropertyChanged(); }
    }

    public bool ShowLength => _nrApe == "4 ape";

    public bool CanGoNext => _step switch
    {
        1 => _selectedModel != null && !string.IsNullOrEmpty(_grosime)
                                    && !string.IsNullOrEmpty(_finisaj)
                                    && _selectedColor != null,
        2 => !string.IsNullOrWhiteSpace(_latimeStreasina)
          && !string.IsNullOrWhiteSpace(_lungimePanta),
        _ => true
    };

    // ── Step 3: Rezultat ───────────────────────────────────────────────────
    int    _totalFoi;
    int    _foiPerPanta;
    double _suprafataUtila;
    double _pretMin, _pretMax;
    string _numeClient = "", _telefonClient = "";
    bool   _cerereTrimisa;

    public int    TotalFoi        { get => _totalFoi;       set { _totalFoi       = value; OnPropertyChanged(); } }
    public int    FoiPerPanta     { get => _foiPerPanta;    set { _foiPerPanta    = value; OnPropertyChanged(); } }
    public double SuprafataUtila  { get => _suprafataUtila; set { _suprafataUtila = value; OnPropertyChanged(); } }
    public double PretMin         { get => _pretMin;        set { _pretMin        = value; OnPropertyChanged(); } }
    public double PretMax         { get => _pretMax;        set { _pretMax        = value; OnPropertyChanged(); } }
    public string NumeClient      { get => _numeClient;     set { _numeClient     = value; OnPropertyChanged(); } }
    public string TelefonClient   { get => _telefonClient;  set { _telefonClient  = value; OnPropertyChanged(); } }
    public bool   CerereTrimisa   { get => _cerereTrimisa;  set { _cerereTrimisa  = value; OnPropertyChanged(); OnPropertyChanged(nameof(CerereaNetrimisa)); } }
    public bool   CerereaNetrimisa => !_cerereTrimisa;

    public string RezumatFoi  => $"{_foiPerPanta} foi/pantă × {NumPante(_nrApe)} pante = {_totalFoi} foi";
    public string RezumatPret => $"{_pretMin:N0} – {_pretMax:N0} lei";

    // ── Commands ───────────────────────────────────────────────────────────
    public ICommand SelectModelCommand   { get; }
    public ICommand SelectFinisajCommand { get; }
    public ICommand SelectGrosimeCommand { get; }
    public ICommand SelectColorCommand   { get; }
    public ICommand SelectNrApeCommand   { get; }
    public ICommand NextCommand          { get; }
    public ICommand BackCommand          { get; }
    public ICommand SubmitCommand        { get; }
    public ICommand ResetCommand         { get; }

    public SheetCalculatorViewModel(IQuoteService quoteService)
    {
        _quotes = quoteService;
        Title   = "Calculator Foi Tablă";

        SelectModelCommand   = new Command<BilkaModel>(m => SelectedModel = m);
        SelectFinisajCommand = new Command<string>(v => Finisaj = v);
        SelectGrosimeCommand = new Command<string>(v => Grosime = v);
        SelectColorCommand   = new Command<BilkaColor>(c => { SelectedColor = c; OnPropertyChanged(nameof(CanGoNext)); });
        SelectNrApeCommand   = new Command<string>(v => NrApe = v);

        NextCommand = new Command(() =>
        {
            if (!CanGoNext) return;
            if (_step == 2) Calculate();
            Step++;
        });

        BackCommand   = new Command(() => { if (_step > 1) Step--; });
        SubmitCommand = new Command(async () => await SubmitAsync());
        ResetCommand  = new Command(Reset);

        // Populate model list and init colors
        foreach (var m in AllModels) Models.Add(m);
        RefreshColors();
    }

    // ── Calculation ────────────────────────────────────────────────────────
    void Calculate()
    {
        if (_selectedModel == null) return;

        double streAsina = Parse(_latimeStreasina);
        double panta     = Parse(_lungimePanta);
        double lungClad  = _nrApe == "4 ape" ? Parse(_lungimeCladire) : streAsina;

        int foiMain    = (int)Math.Ceiling(streAsina / _selectedModel.UsefulWidth);
        int foiLateral = _nrApe == "4 ape" ? (int)Math.Ceiling(lungClad / _selectedModel.UsefulWidth) : 0;

        _foiPerPanta = foiMain;

        TotalFoi = _nrApe switch
        {
            "1 apă" => foiMain,
            "2 ape" => foiMain * 2,
            "4 ape" => foiMain * 2 + foiLateral * 2,
            _       => foiMain * 2
        };

        double supMain    = foiMain    * panta * _selectedModel.UsefulWidth;
        double supLateral = foiLateral * panta * _selectedModel.UsefulWidth * 0.5;
        SuprafataUtila    = Math.Round(_nrApe == "4 ape" ? supMain * 2 + supLateral : supMain * NumPante(_nrApe), 2);

        // Price modifier by finish
        double finishMod = _finisaj switch
        {
            "Mat"        => 1.10,
            "Grande Mat" => 1.22,
            "Wood"       => 1.35,
            "Magnelis"   => 1.20,
            _            => 1.00   // Lucios
        };
        // Price modifier by thickness
        double thickMod = _grosime switch
        {
            "0.40" => 0.88,
            "0.45" => 0.96,
            "0.50" => 1.00,
            "0.60" => 1.18,
            _      => 1.00
        };

        double priceBase = SuprafataUtila * _selectedModel.BasePricePerMp * finishMod * thickMod;
        PretMin = Math.Round(priceBase * 0.90, 0);
        PretMax = Math.Round(priceBase * 1.10, 0);

        OnPropertyChanged(nameof(RezumatFoi));
        OnPropertyChanged(nameof(RezumatPret));
    }

    static int NumPante(string nrApe) => nrApe switch
    {
        "1 apă" => 1, "2 ape" => 2, "4 ape" => 4, _ => 2
    };

    static double Parse(string s)
    {
        s = s.Replace(",", ".");
        return double.TryParse(s, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0;
    }

    // ── Submit ─────────────────────────────────────────────────────────────
    async Task SubmitAsync()
    {
        if (IsBusy || _cerereTrimisa) return;
        if (string.IsNullOrWhiteSpace(_numeClient) || string.IsNullOrWhiteSpace(_telefonClient))
        {
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                "Date incomplete", "Introduceți numele și telefonul.", "OK");
            return;
        }
        IsBusy = true;
        try
        {
            var notes =
                $"CALCULATOR FOI TABLA BILKA\n\n" +
                $"Model: Bilka {_selectedModel!.Name}\n" +
                $"Finisaj: {_finisaj} | Grosime: {_grosime}mm | Culoare: {_selectedColor?.Code} {_selectedColor?.Name}\n" +
                $"Tip acoperis: {_nrApe}\n" +
                $"Latime streasina: {_latimeStreasina} m | Lungime panta: {_lungimePanta} m\n" +
                $"Numar foi: {_totalFoi} buc ({RezumatFoi})\n" +
                $"Suprafata utila: {_suprafataUtila} mp\n" +
                $"Pret estimat tabla: {RezumatPret}\n" +
                $"Telefon: {_telefonClient}";

            var ok = await _quotes.SubmitQuoteAsync(
                productId:   null,
                productName: $"Bilka {_selectedModel.Name} {_finisaj} {_grosime}mm {_selectedColor?.Code}",
                quantity:    (decimal)_suprafataUtila,
                unit:        "mp",
                notes:       notes,
                guestName:   _numeClient,
                guestEmail:  null);

            if (ok) CerereTrimisa = true;
            else
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                    "Eroare", "Nu s-a putut trimite cererea. Verificati conexiunea.", "OK");
        }
        finally { IsBusy = false; }
    }

    void Reset()
    {
        _selectedModel  = null;
        _finisaj        = "Lucios";
        _grosime        = "0.50";
        _selectedColor  = null;
        _nrApe          = "2 ape";
        LatimeStreasina = LungimePanta = LungimeCladire = "";
        TotalFoi = FoiPerPanta = 0;
        SuprafataUtila  = PretMin = PretMax = 0;
        NumeClient = TelefonClient = "";
        CerereTrimisa = false;
        Thicknesses.Clear();
        RefreshColors();
        OnPropertyChanged(nameof(SelectedModel));
        OnPropertyChanged(nameof(Finisaj));
        OnPropertyChanged(nameof(Grosime));
        OnPropertyChanged(nameof(SelectedColor));
        OnPropertyChanged(nameof(ShowProductConfig));
        OnPropertyChanged(nameof(GrandeMatDisponibil));
        OnPropertyChanged(nameof(WoodDisponibil));
        Step = 1;
    }
}
