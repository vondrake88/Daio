using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class RoofCalculatorViewModel : BaseViewModel
{
    readonly IQuoteService _quoteService;
    readonly IAuthService  _authService;

    // ── Step tracking ──────────────────────────────────────────────────────
    int _currentStep = 1;
    public const int TotalSteps = 19;

    public int CurrentStep
    {
        get => _currentStep;
        set
        {
            _currentStep = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StepLabel));
            OnPropertyChanged(nameof(Progress));
            OnPropertyChanged(nameof(ShowBackButton));
            OnPropertyChanged(nameof(IsResultStep));
            OnPropertyChanged(nameof(IsNotResultStep));
            OnPropertyChanged(nameof(ShowSuprafataInput));
            OnPropertyChanged(nameof(ShowDimensiuniInput));
            for (int i = 1; i <= TotalSteps + 1; i++)
                OnPropertyChanged($"IsStep{i}");
        }
    }

    public string StepLabel => IsResultStep ? "Rezultat" : $"Pasul {_currentStep} din {TotalSteps}";
    public double Progress   => IsResultStep ? 1.0 : (double)_currentStep / TotalSteps;
    public bool ShowBackButton => _currentStep > 1;
    public bool IsResultStep      => _currentStep == TotalSteps + 1;
    public bool IsNotResultStep   => !IsResultStep;

    public bool IsStep1  => _currentStep == 1;
    public bool IsStep2  => _currentStep == 2;
    public bool IsStep3  => _currentStep == 3;
    public bool IsStep4  => _currentStep == 4;
    public bool IsStep5  => _currentStep == 5;
    public bool IsStep6  => _currentStep == 6;
    public bool IsStep7  => _currentStep == 7;
    public bool IsStep8  => _currentStep == 8;
    public bool IsStep9  => _currentStep == 9;
    public bool IsStep10 => _currentStep == 10;
    public bool IsStep11 => _currentStep == 11;
    public bool IsStep12 => _currentStep == 12;
    public bool IsStep13 => _currentStep == 13;
    public bool IsStep14 => _currentStep == 14;
    public bool IsStep15 => _currentStep == 15;
    public bool IsStep16 => _currentStep == 16;
    public bool IsStep17 => _currentStep == 17;
    public bool IsStep18 => _currentStep == 18;
    public bool IsStep19 => _currentStep == 19;

    // ── Step 1: Număr ape ──────────────────────────────────────────────────
    string _nrApe = "";
    public string NrApe { get => _nrApe; set { _nrApe = value; OnPropertyChanged(); } }

    // ── Step 2: Model țiglă ────────────────────────────────────────────────
    string _modelTigla = "";
    public string ModelTigla { get => _modelTigla; set { _modelTigla = value; OnPropertyChanged(); } }

    // All Bilka tile models (shared with SheetCalculator)
    public List<BilkaModel> TiglaModels { get; } = SheetCalculatorViewModel.AllModels;

    // ── Step 3: Grosime ────────────────────────────────────────────────────
    string _grosime = "";
    public string Grosime
    {
        get => _grosime;
        set
        {
            _grosime = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(GrandMatDisponibil));
            OnPropertyChanged(nameof(WoodDisponibil));
            // Grande Mat and Wood only available for 0.5mm — reset textura if invalid
            if (value != "0.5mm" && (_textura == "Grande Mat" || _textura == "Wood"))
                Textura = "";
        }
    }

    // ── Step 4: Durată ─────────────────────────────────────────────────────
    string _durata = "";
    public string Durata { get => _durata; set { _durata = value; OnPropertyChanged(); } }

    // ── Step 5: Textură ────────────────────────────────────────────────────
    string _textura = "";
    public string Textura
    {
        get => _textura;
        set
        {
            _textura = value;
            OnPropertyChanged();
            RefreshRoofColors();
        }
    }
    public bool GrandMatDisponibil => _grosime == "0.5mm";
    public bool WoodDisponibil     => _grosime == "0.5mm";

    // ── Step 6: Culoare (dynamic based on Textura) ─────────────────────────
    public ObservableCollection<BilkaColor> RoofColors { get; } = new();

    BilkaColor? _selectedRoofColor;
    public BilkaColor? SelectedRoofColor
    {
        get => _selectedRoofColor;
        set
        {
            _selectedRoofColor = value;
            OnPropertyChanged();
            // Keep Culoare as a display string for the summary
            Culoare = value != null ? value.Label : "";
        }
    }

    string _culoare = "";
    public string Culoare { get => _culoare; set { _culoare = value; OnPropertyChanged(); } }

    void RefreshRoofColors()
    {
        var list = _textura switch
        {
            "Mat"        => SheetCalculatorViewModel.MatColors,
            "Grande Mat" => SheetCalculatorViewModel.GrandeMatColors,
            "Wood"       => SheetCalculatorViewModel.WoodColors,
            "Magnelis"   => SheetCalculatorViewModel.MagnelisColors,
            _            => SheetCalculatorViewModel.LuciosColors
        };
        RoofColors.Clear();
        foreach (var c in list) RoofColors.Add(c);
        if (_selectedRoofColor == null || !list.Any(c => c.Code == _selectedRoofColor.Code))
            SelectedRoofColor = null;
    }

    // ── Step 7: Accesorii ──────────────────────────────────────────────────
    string _accesorii = "";
    public string Accesorii { get => _accesorii; set { _accesorii = value; OnPropertyChanged(); } }

    // ── Step 8: Folie anticondens ──────────────────────────────────────────
    string _folie = "";
    public string Folie { get => _folie; set { _folie = value; OnPropertyChanged(); } }

    // ── Step 9: Coșuri de fum ──────────────────────────────────────────────
    int _cosuriFum;
    public int CosuriFum { get => _cosuriFum; set { _cosuriFum = Math.Clamp(value, 0, 5); OnPropertyChanged(); } }

    // ── Step 10: Jgheaburi ─────────────────────────────────────────────────
    string _jgheaburi = "";
    public string Jgheaburi { get => _jgheaburi; set { _jgheaburi = value; OnPropertyChanged(); } }

    // ── Step 11: Burlane ───────────────────────────────────────────────────
    string _burlane = "";
    public string Burlane { get => _burlane; set { _burlane = value; OnPropertyChanged(); } }

    // ── Step 12: Suprafață ─────────────────────────────────────────────────
    string _stieSuprafata = "";
    public string StieSuprafata
    {
        get => _stieSuprafata;
        set
        {
            _stieSuprafata = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ShowSuprafataInput));
            OnPropertyChanged(nameof(ShowDimensiuniInput));
            Suprafata = LungimeCasa = LatimeCasa = "";
        }
    }

    public bool ShowSuprafataInput  => _stieSuprafata == "Da";
    public bool ShowDimensiuniInput => _stieSuprafata == "Nu";

    string _suprafata = "";
    public string Suprafata { get => _suprafata; set { _suprafata = value; OnPropertyChanged(); } }

    string _lungimeCasa = "";
    public string LungimeCasa { get => _lungimeCasa; set { _lungimeCasa = value; OnPropertyChanged(); } }

    string _latimeCasa = "";
    public string LatimeCasa { get => _latimeCasa; set { _latimeCasa = value; OnPropertyChanged(); } }

    // ── Step 13: Pazie metalică ────────────────────────────────────────────
    string _pazie = "";
    public string Pazie { get => _pazie; set { _pazie = value; OnPropertyChanged(); } }

    // ── Step 14: Ferestre/luminator ────────────────────────────────────────
    string _ferestre = "";
    public string Ferestre { get => _ferestre; set { _ferestre = value; OnPropertyChanged(); } }

    // ── Step 15: Consultant ────────────────────────────────────────────────
    string _consultant = "";
    public string Consultant { get => _consultant; set { _consultant = value; OnPropertyChanged(); } }

    // ── Step 16: Termen livrare ────────────────────────────────────────────
    string _termen = "";
    public string TermenLivrare { get => _termen; set { _termen = value; OnPropertyChanged(); } }

    // ── Step 17: Județ ─────────────────────────────────────────────────────
    string _judet = "";
    public string Judet { get => _judet; set { _judet = value; OnPropertyChanged(); } }

    public List<string> Judete { get; } =
    [
        "Alba","Arad","Argeș","Bacău","Bihor","Bistrița-Năsăud","Botoșani","Brașov",
        "Brăila","Buzău","Caraș-Severin","Călărași","Cluj","Constanța","Covasna",
        "Dâmbovița","Dolj","Galați","Giurgiu","Gorj","Harghita","Hunedoara","Ialomița",
        "Iași","Ilfov","Maramureș","Mehedinți","Mureș","Neamț","Olt","Prahova",
        "Satu Mare","Sălaj","Sibiu","Suceava","Teleorman","Timiș","Tulcea","Vaslui",
        "Vâlcea","Vrancea","București"
    ];

    // ── Step 18: Nume ──────────────────────────────────────────────────────
    string _numeClient = "";
    public string NumeClient { get => _numeClient; set { _numeClient = value; OnPropertyChanged(); } }

    // ── Step 19: Telefon ───────────────────────────────────────────────────
    string _telefonClient = "";
    public string TelefonClient { get => _telefonClient; set { _telefonClient = value; OnPropertyChanged(); } }

    // ── Result ─────────────────────────────────────────────────────────────
    string _pretMinim = "";
    string _pretMaxim = "";
    string _rezumat   = "";
    bool   _ofertaTrimisa;

    public string PretMinim     { get => _pretMinim;     set { _pretMinim     = value; OnPropertyChanged(); OnPropertyChanged(nameof(PretEstimat)); } }
    public string PretMaxim     { get => _pretMaxim;     set { _pretMaxim     = value; OnPropertyChanged(); OnPropertyChanged(nameof(PretEstimat)); } }
    public string PretEstimat   => $"{_pretMinim} – {_pretMaxim} lei";
    public string Rezumat       { get => _rezumat;       set { _rezumat       = value; OnPropertyChanged(); } }
    public bool   OfertaTrimisa { get => _ofertaTrimisa; set { _ofertaTrimisa = value; OnPropertyChanged(); OnPropertyChanged(nameof(OfertaNeTrimisa)); } }
    public bool   OfertaNeTrimisa => !_ofertaTrimisa;

    // ── Commands ───────────────────────────────────────────────────────────
    public ICommand NextCommand              { get; }
    public ICommand BackCommand              { get; }
    public ICommand SelectNrApeCommand      { get; }
    public ICommand SelectModelTiglaCommand { get; }
    public ICommand SelectGrosimeCommand    { get; }
    public ICommand SelectDurataCommand     { get; }
    public ICommand SelectTexturaCommand    { get; }
    public ICommand SelectCuloareCommand    { get; }
    public ICommand SelectAccesoriiCommand  { get; }
    public ICommand SelectFolieCommand      { get; }
    public ICommand IncreaseCosCommand      { get; }
    public ICommand DecreaseCosCommand      { get; }
    public ICommand SelectJgheaburiCommand  { get; }
    public ICommand SelectBurlaneCommand    { get; }
    public ICommand SelectStieSuprafataCmd  { get; }
    public ICommand SelectPazieCommand      { get; }
    public ICommand SelectFerestreCommand   { get; }
    public ICommand SelectConsultantCommand { get; }
    public ICommand SelectTermenCommand     { get; }
    public ICommand SubmitCommand           { get; }
    public ICommand NewCalculationCommand   { get; }

    public RoofCalculatorViewModel(IQuoteService quoteService, IAuthService authService)
    {
        _quoteService = quoteService;
        _authService  = authService;
        Title = "Calculator Acoperiș";

        NextCommand = new Command(() =>
        {
            if (_currentStep == TotalSteps)
            {
                CalculatePrice();
                CurrentStep = TotalSteps + 1;
            }
            else
                CurrentStep++;
        });

        BackCommand = new Command(() => { if (_currentStep > 1) CurrentStep--; });

        SelectNrApeCommand      = new Command<string>(v => { NrApe = v;           GoNext(); });
        SelectModelTiglaCommand = new Command<string>(v => { ModelTigla = v;      GoNext(); });
        SelectGrosimeCommand    = new Command<string>(v => { Grosime = v;         GoNext(); });
        SelectDurataCommand     = new Command<string>(v => { Durata = v;          GoNext(); });
        SelectTexturaCommand    = new Command<string>(v => { Textura = v;         GoNext(); });
        SelectCuloareCommand    = new Command<BilkaColor>(c => { SelectedRoofColor = c; GoNext(); });
        SelectAccesoriiCommand  = new Command<string>(v => { Accesorii = v;       GoNext(); });
        SelectFolieCommand      = new Command<string>(v => { Folie = v;           GoNext(); });
        SelectJgheaburiCommand  = new Command<string>(v => { Jgheaburi = v;       GoNext(); });
        SelectBurlaneCommand    = new Command<string>(v => { Burlane = v;         GoNext(); });
        SelectPazieCommand      = new Command<string>(v => { Pazie = v;           GoNext(); });
        SelectFerestreCommand   = new Command<string>(v => { Ferestre = v;        GoNext(); });
        SelectConsultantCommand = new Command<string>(v => { Consultant = v;      GoNext(); });
        SelectTermenCommand     = new Command<string>(v => { TermenLivrare = v;   GoNext(); });
        SelectStieSuprafataCmd  = new Command<string>(v => { StieSuprafata = v; });

        IncreaseCosCommand = new Command(() => CosuriFum++);
        DecreaseCosCommand = new Command(() => CosuriFum--);

        SubmitCommand         = new Command(async () => await SubmitAsync());
        NewCalculationCommand = new Command(ResetAll);

        // Init color list
        RefreshRoofColors();
    }

    void GoNext() => NextCommand.Execute(null);

    // ── Calcul preț ────────────────────────────────────────────────────────
    void CalculatePrice()
    {
        double suprafata = GetSuprafata();

        // Base price per m² by thickness × texture
        double pretBaza = (Grosime, Textura) switch
        {
            ("0.4mm",  "Lucios")     => 32,
            ("0.4mm",  "Mat")        => 37,
            ("0.45mm", "Lucios")     => 40,
            ("0.45mm", "Mat")        => 46,
            ("0.5mm",  "Lucios")     => 48,
            ("0.5mm",  "Mat")        => 55,
            ("0.5mm",  "Grande Mat") => 63,
            ("0.5mm",  "Wood")       => 70,
            ("0.6mm",  "Lucios")     => 65,
            ("0.6mm",  "Mat")        => 75,
            (_,        "Magnelis")   => 58,
            _                        => 48
        };

        // Small premium per model type
        double modelMod = ModelTigla switch
        {
            var m when m.Contains("Dacic") || m.Contains("Iberic") || m.Contains("Gotic") => 1.05,
            var m when m.Contains("Retro")                                                 => 1.08,
            var m when m.Contains("Hellenic") || m.Contains("Adriatic")                   => 1.03,
            _                                                                               => 1.00
        };

        double total = suprafata * pretBaza * modelMod;

        if (Accesorii == "Da") total += total * 0.20;
        if (Folie == "Da")     total += suprafata * 8;

        total += CosuriFum * 400;

        double perim = Math.Sqrt(suprafata) * 4; // estimare perimetru
        if (Jgheaburi == "Da 125mm") total += perim * 22;
        if (Jgheaburi == "Da 150mm") total += perim * 32;
        if (Burlane == "Da" && Jgheaburi != "Nu")
            total += perim * (Jgheaburi == "Da 125mm" ? 22 : 32) * 0.25;

        if (Pazie == "Da") total += perim * 25;

        total += Ferestre switch
        {
            "Da, ferestre de mansardă" => 1200,
            "Da, luminator"            => 2500,
            "Ambele"                   => 3700,
            _                         => 0
        };

        PretMinim = $"{(long)(total * 0.85):N0}";
        PretMaxim = $"{(long)(total * 1.15):N0}";
        Rezumat   = BuildSummary(suprafata);
    }

    double GetSuprafata()
    {
        if (StieSuprafata == "Da" && double.TryParse(Suprafata.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double s))
            return s;

        double l = double.TryParse(LungimeCasa.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double lv) ? lv : 10;
        double w = double.TryParse(LatimeCasa.Replace(",", "."),  System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double wv) ? wv : 8;
        double factor = NrApe switch { "1 apă" => 1.15, "2 ape" => 1.25, "3 ape" => 1.40, "4 ape" => 1.55, _ => 1.75 };
        return l * w * factor;
    }

    string BuildSummary(double suprafata) =>
        $"Acoperiș {NrApe} · {suprafata:N0} m²\n" +
        $"Model: Bilka {ModelTigla}\n" +
        $"Tablă {Grosime} · {Textura} · {Culoare}\n" +
        $"Accesorii: {Accesorii} · Folie anticondens: {Folie}\n" +
        $"Coșuri fum: {CosuriFum} · Jgheaburi: {Jgheaburi} · Burlane: {Burlane}\n" +
        $"Pazie: {Pazie} · Ferestre/luminator: {Ferestre}\n" +
        $"Consultant la domiciliu: {Consultant} · Livrare: {TermenLivrare}\n" +
        $"Județ: {Judet}";

    // ── Submit ─────────────────────────────────────────────────────────────
    async Task SubmitAsync()
    {
        if (IsBusy || OfertaTrimisa) return;
        IsBusy = true;
        try
        {
            var notes = $"CALCULATOR ACOPERIS\n\n{Rezumat}\n\nPret estimat: {PretEstimat}\nTelefon: {TelefonClient}";
            var success = await _quoteService.SubmitQuoteAsync(
                productId:   null,
                productName: "Sistem Acoperis Complet",
                quantity:    1,
                unit:        "set",
                notes:       notes,
                guestName:   NumeClient,
                guestEmail:  null);

            if (success)
                OfertaTrimisa = true;
            else
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                    "Eroare", "Nu s-a putut trimite cererea. Verificați conexiunea și încercați din nou.", "OK");
        }
        finally { IsBusy = false; }
    }

    // ── Reset ──────────────────────────────────────────────────────────────
    void ResetAll()
    {
        NrApe = ModelTigla = Grosime = Durata = Textura = Culoare = Accesorii = Folie = "";
        Jgheaburi = Burlane = StieSuprafata = Suprafata = LungimeCasa = LatimeCasa = "";
        Pazie = Ferestre = Consultant = TermenLivrare = Judet = NumeClient = TelefonClient = "";
        CosuriFum = 0;
        OfertaTrimisa = false;
        PretMinim = PretMaxim = Rezumat = "";
        _selectedRoofColor = null;
        OnPropertyChanged(nameof(SelectedRoofColor));
        RefreshRoofColors();
        CurrentStep = 1;
    }
}
