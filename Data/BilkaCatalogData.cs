using Daio.Models;

namespace Daio.Data;

/// <summary>
/// Static Bilka product catalog — source of truth for structure, names and specs.
/// Images and descriptions sourced from experttabla.ro individual product pages.
/// Prices come from the backend API (merged in ProductService).
/// </summary>
public static class BilkaCatalogData
{
    // ── Stable local IDs ──────────────────────────────────────────────────────
    public const string IdSistemeAcoperis = "bilka-sisteme-acoperis";
    public const string IdSipcaGard       = "bilka-sipca-gard";
    public const string IdFolii           = "bilka-folii";

    // ── Subcategory constants ─────────────────────────────────────────────────
    public const string SubTigla        = "Țiglă Metalică";
    public const string SubPluvial      = "Sistem Pluvial";
    public const string SubAccPluvial   = "Accesorii Sistem Pluvial";
    public const string SubAccTigla     = "Accesorii Țiglă Metalică";
    public const string SubAccAuxiliare = "Accesorii Auxiliare";

    // ── Image CDN roots ───────────────────────────────────────────────────────
    const string Et  = "https://object-store.eu-east-1.acvile.cloud/experttabla";
    const string Cdn = "https://www.bilka.ro/wp-content/uploads";
    const string Acc = $"{Et}/accessories/Bilka";   // accesorii individuale
    const string Smp = $"{Et}/simple-accessories/Bilka"; // accesorii simple

    // ── Țiglă Metalică ───────────────────────────────────────────────────────
    const string ImgClasic        = $"{Et}/tiles/clasic/lucios-3005.webp";
    const string ImgBalcanic      = $"{Et}/tiles/balcanic/lucios-3000.webp";
    const string ImgGotic         = $"{Et}/tiles/gotic/lucios-3000.webp";
    const string ImgIberic        = $"{Et}/tiles/iberic/lucios-3000.webp";
    const string ImgBritanic      = $"{Et}/tiles/britanic/lucios-3000.webp";
    const string ImgBritanicRetro = $"{Et}/tiles/britanic%20retro/lucios-3000.webp";
    const string ImgDacic         = $"{Et}/tiles/dacic/lucios-3000.webp";
    const string ImgDacicModular  = $"{Et}/prod/tabla-acoperis/Bilka/dacic-modular-6944c.png";
    const string ImgHellenic      = $"{Et}/tiles/hellenic/lucios-3000.webp";
    const string ImgAdriaticE     = $"{Et}/tiles/adriatic/lucios-3000.webp";
    const string ImgRomanic       = $"{Cdn}/2020/03/tigla-metalica-romanic-9.jpg";

    // ── Retro Panel / Duo ─────────────────────────────────────────────────────
    const string ImgRetroPanel          = $"{Et}/tiles/retropanel/lucios-3000.webp";
    const string ImgRetroPanelPlus      = $"{Et}/prod/tabla-acoperis/Bilka/retropanel-plus-3d890.png";
    const string ImgRetroPanelFlat      = $"{Et}/prod/tabla-acoperis/Bilka/retropanel-flat-b751a.png";
    const string ImgRetroPanelPlusFlat  = $"{Et}/prod/tabla-acoperis/Bilka/retropanel-plus-flat-43304.png";
    const string ImgRetroPanelMicro     = $"{Et}/prod/tabla-acoperis/Bilka/retropanel-miro-ribs-aef13.png";
    const string ImgRetroPanelPlusMicro = $"{Et}/prod/tabla-acoperis/Bilka/retropanel-plus-micro-ribs-5a5c7.png";
    const string ImgRetroPanelDblLine   = $"{Et}/prod/tabla-acoperis/Bilka/retropanel-plus-double-line-57d48.png";
    const string ImgRetroDuo            = $"{Et}/tiles/retro%20duo/lucios-3000.webp";

    // ── Tablă cutată / fluită ─────────────────────────────────────────────────
    const string ImgTablaFluita = $"{Et}/tiles/tabla%20faltuita%20dx51/lucios-3000.webp";
    const string ImgTablaT8     = $"{Et}/tiles/t8/lucios-3005.webp";
    const string ImgTablaS18    = $"{Et}/tiles/s18/lucios-3005.webp";
    const string ImgTablaT18    = $"{Et}/tiles/t18/lucios-3005.webp";
    const string ImgTablaT35    = $"{Et}/tiles/t35/lucios-3005.webp";
    const string ImgTablaT45    = $"{Et}/tiles/t45/lucios-3005.webp";

    // ── Sistem pluvial ────────────────────────────────────────────────────────
    const string ImgJgheab150     = $"{Et}/rainSystem/Bilka/As1YrVdHI9BA9FHB7OpqZOPdDaUGn0clPRLw099f.png";
    const string ImgJgheab125     = $"{Et}/rainSystem/Bilka/fkDf6rifUcU41u9TydcMYPJ1aAe7DbLOJ2oitJ9N.png";
    const string ImgCarlig160     = $"{Et}/rainSystem/Bilka/0b9hta0gQkE3a2GvnHGtLOSViOxYQILv2AfDme8n.png";
    const string ImgCarlig210     = $"{Et}/rainSystem/Bilka/NqCgWwconOfYxdMJ8onP6bO3LblHHjXcP91aCbi8.png";
    const string ImgCarligCombi   = $"{Et}/rainSystem/Bilka/msPtXc8pMW8nvOldxAgcaG8EGCb0Y2gxGO0wC7j9.png";
    const string ImgCarligRasucit = $"{Et}/rainSystem/Bilka/BOanftj4LG2zkvizj76nDFVIDwkeBcDynJurljvq.png";
    const string ImgCarligReglabil= $"{Et}/accesorii-sistem-pluvial/Bilka/carlig-jgheab-reglabil-o150.jpg";
    const string ImgBridaJgheab   = $"{Et}/rainSystem/Bilka/XHlirQpzwrXOoIf3c1R6sTpSzQU7PwEhr520QGfA.png";
    const string ImgPluvialExtra  = $"{Cdn}/2025/04/sistem-scaled.jpg";

    // ── Accesorii Țiglă — imagini individuale per produs ─────────────────────
    const string ImgCoamaMare          = $"{Acc}/sCbSfMklYXnpdctJnrB4I4VLQhdEZ82QPNMRmV9W.jpg";
    const string ImgCoamaMica          = $"{Acc}/7erP6hfw7NKKEfhksjrBoUtXOHFCMkwcsm6ZI8lc.jpg";
    const string ImgInchidereCoama     = $"{Acc}/TH7plqJLb0wFlErZgusEGag5uCEozR0exSkXRrul.jpg";
    const string ImgCapacCoama         = $"{Acc}/3IXnvU2ApaeXX738osmpWaYsdLwjyCchjRktC4wm.jpg";
    const string ImgDolie              = $"{Acc}/fZyPUhoXpCw6gnsR2ImqHcueZzL4lnYCFge1Xrsg.jpg";
    const string ImgBorduraStreasina   = $"{Acc}/4q1VGMelRmVHKO37OhEr7zd4NK33zQFujwzmCS7R.jpg";
    const string ImgBorduraPerete      = $"{Acc}/2wWpOZWGYKZMKi5T2EjtgR2ljE8FHTlgEiyfbJ8l.jpg";
    const string ImgBorduraFronton     = $"{Acc}/AQw6gw5Rr2axPKh9pDg9RLvcPLlUOEuHMhcipPtX.jpg";
    const string ImgFixareZid          = $"{Acc}/YnWohwsVR0Lp3SLQXjsbHyQUDZFCNoQcGFqkwbkm.jpg";
    const string ImgRuperePantaConv    = $"{Acc}/5bCEbi3q6OQUU4ANkwFavhd3PxxpvVZSlkA8D4IS.jpg";
    const string ImgRuperePantaConc    = $"{Acc}/q3db5tOgcsrlqYI4AQMmc2ARbtQJXg5NBvIA2BSo.jpg";
    const string ImgParavant           = $"{Acc}/085UZ5gMIrUvfTYtA1z2TfCi35RN9CQK9iGs1fd8.jpg";
    const string ImgOpritorZapada      = $"{Acc}/2yTEhu9Vsz3w0bBE2DKrxexGDwanQVTjdlqp6uPQ.jpg";
    const string ImgOpritorZapadaOmega = $"{Acc}/pQgHHeKY8SMnuMsETtBmPI2ovDqthMdABRgBzwQI.jpg";
    const string ImgSetCosFum          = $"{Acc}/EXYNQ5BZbVn2sKjhgNs9oU3x9vRinvNHVASXsqMG.jpg";
    const string ImgColectorFronton    = $"{Acc}/eHlrohprGVxmgJ5DiVucoJKgGXeLHYaWPTYd3sJM.jpg";
    const string ImgBandaBituminoasa   = $"{Et}/accesorii-simple/Bilka/banda-bituminoasa-30-cm-10-ml.jpg";

    // ── Accesorii Retro Panel ─────────────────────────────────────────────────
    const string ImgCoamaRetro            = $"{Acc}/gSaIU0dApy3byhUpzQlZ2Urb8Ggu1Tp9nJmU3ult.png";
    const string ImgSemicoamaRetro        = $"{Acc}/hSgCHJhgCWwy5Vb9BZMlxJjedj4MnCFVPin1q2U2.png";
    const string ImgSuportCoamaRetro      = $"{Acc}/Krr3EAFlmvc9s75yFKrugcru5ruRKLjLigzHHRQG.png";
    const string ImgDolieRetro            = $"{Acc}/4ikMoMxum1xkylPAw0QtQJkjDVRvQt6S4pdNO31k.png";
    const string ImgBorduraStreasRetro    = $"{Acc}/6lBHjYgmKlAgo0agmbtfGiYmmj6U9C15HaoWTiOr.png";
    const string ImgBorduraPereteLatRetro = $"{Acc}/d3n3xh5Mqni6TQBJgwWlYg2GkWHHjhfVV55AUjuB.png";
    const string ImgBorduraPereteOrRetro  = $"{Acc}/5dNqaOz2vXTZpl3Jx3e21OQsTfsVFHvqnsNnTGTF.png";
    const string ImgBorduraFrontonRetro   = $"{Acc}/8uRqJHsJVvzm4yGjdySE88qoU5O6paNfhx0PcYE7.png";

    // ── Folie & membrane ──────────────────────────────────────────────────────
    const string ImgFolieAnticondens = $"{Smp}/iGrmPRcAjUzxuLRX5EsKPzGPRH30hnVYWDVrgjk2.png";
    const string ImgFolieAlu90       = $"{Smp}/sfhOHeLGG7ePxBqfkOJMeWzLZVPrbfEi5W5ldNqW.webp";
    const string ImgFolieAlu150      = $"{Cdn}/2023/10/Folie-BILKA-AL-150_small-300x197.png";
    const string ImgFolieAntiDrop    = $"{Cdn}/2019/07/Rola_condens_antidrop_06-11-2018-300x196.png";

    // ── Șipcă gard ────────────────────────────────────────────────────────────
    const string ImgSipcaBerna = $"{Et}/fenceSlats/Bilka/sipca%20metalica%20berna/lucios-3005.webp";
    const string ImgSipcaHaga  = $"{Et}/fenceSlats/Bilka/sipca%20metalica%20haga/lucios-3005.webp";
    const string ImgSipcaOslo  = $"{Et}/fenceSlats/Bilka/sipca%20metalica%20oslo/lucios-3005.webp";
    const string ImgSipcaSofia = $"{Et}/fenceSlats/Bilka/sipca%20metalica%20sofia/lucios-3005.webp";

    // ── Fallback pentru produse fără imagine individuală ──────────────────────
    const string ImgAccesoriiGeneric = $"{Acc}/sCbSfMklYXnpdctJnrB4I4VLQhdEZ82QPNMRmV9W.jpg";

    // ─────────────────────────────────────────────────────────────────────────
    // CATEGORIES
    // ─────────────────────────────────────────────────────────────────────────
    public static List<Category> GetCategories() =>
    [
        new()
        {
            Id        = IdSistemeAcoperis,
            Name      = "Sisteme de Acoperiș",
            Subtitle  = "Țiglă metalică, sistem pluvial și accesorii",
            IconName  = "🏠",
            CardColor = Color.FromArgb("#B71C1C"),
        },
        new()
        {
            Id        = IdSipcaGard,
            Name      = "Șipcă Metalică de Gard",
            Subtitle  = "Modele Berna, Sofia, Haga, Oslo",
            IconName  = "🧱",
            CardColor = Color.FromArgb("#1B5E20"),
        },
        new()
        {
            Id        = IdFolii,
            Name      = "Folii & Membrane",
            Subtitle  = "Folie difuzie și termoreflexivă BILKA",
            IconName  = "🌿",
            CardColor = Color.FromArgb("#004D40"),
        },
    ];

    // ─────────────────────────────────────────────────────────────────────────
    // PRODUCTS by category
    // ─────────────────────────────────────────────────────────────────────────
    public static List<Product> GetProductsByCategory(string categoryId) => categoryId switch
    {
        IdSistemeAcoperis => [.. TiglaProduse, .. PluvialProduse, .. AccPluvialProduse, .. AccTiglaProduse, .. AccAuxiliareProduse],
        IdSipcaGard       => SipcaGardProduse,
        IdFolii           => FoliiProduse,
        _                 => [],
    };

    // =========================================================================
    // 1. ȚIGLĂ METALICĂ
    // =========================================================================
    static readonly List<Product> TiglaProduse =
    [
        P("bilka-clasic",          SubTigla, "Clasic",
            "Profilată din oțel 0.40–0.60mm, zincat (Z225–Z275) · Lăț. utilă 1120mm · Total 1200mm · Modul 350/400mm · H cută 40mm · 3–5 kg/m² · Pantă min. 8° · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgClasic),
        P("bilka-dacic",           SubTigla, "Dacic",
            "Îmbină stilul tradițional cu inovația modernă · Oțel 0.45–0.60mm, zincat · Lăț. utilă 1055mm · Total 1180mm · Modul 350/375/400mm · H totală 39mm · 4–5 kg/m² · Pantă min. 8° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgDacic),
        P("bilka-dacic-modular",   SubTigla, "Dacic Modular",
            "Tablă tip țiglă modulară · Oțel 0.45–0.60mm, zincat · Lăț. utilă 1055mm · Total 1180mm · Modul 350mm · Lungime min. 370mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgDacicModular),
        P("bilka-gotic",           SubTigla, "Gotic",
            "Profilată din oțel 0.45–0.60mm, zincat (Z225–Z275) · Lăț. utilă 1100mm · Total 1180mm · Modul 350/400mm · H totală 47mm · 4–5 kg/m² · Pantă min. 8° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgGotic),
        P("bilka-balcanic",        SubTigla, "Balcanic",
            "Profilată din oțel 0.45–0.60mm, zincat (Z225–Z275) · Lăț. utilă 1080mm · Total 1180mm · Modul 350/400mm · H totală 47mm · 4–5 kg/m² · Pantă min. 8° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgBalcanic),
        P("bilka-iberic",          SubTigla, "Iberic",
            "Profilată din oțel 0.45–0.60mm, zincat (Z225–Z275) · Lăț. utilă 1080mm · Total 1180mm · Modul 350/400mm · H totală 47mm · 4–5 kg/m² · Pantă min. 8° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgIberic),
        P("bilka-britanic",        SubTigla, "Britanic",
            "Profilată din oțel 0.45–0.60mm, zincat (Z225–Z275) · Lăț. utilă 1135mm · Total 1210mm · Modul 350/400mm · H totală 40mm · 4–5 kg/m² · Pantă min. 15° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgBritanic),
        P("bilka-britanic-retro",  SubTigla, "Britanic Retro",
            "Profilată din oțel 0.45–0.60mm, zincat (Z225–Z275) · Lăț. utilă 1135mm · Total 1210mm · H totală 11.5mm · 4–5 kg/m² · Pantă min. 15° · Lungime max 8000mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgBritanicRetro),
        P("bilka-hellenic",        SubTigla, "Hellenic",
            "Striații proeminente · Sistem inovativ de îmbinare laterală · Oțel 0.45–0.60mm, zincat · Lăț. utilă 1095mm · Total 1210mm · Modul 350/400mm · H totală 42mm · 4–5 kg/m² · Pantă min. 8° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgHellenic),
        P("bilka-adriatic",        SubTigla, "Adriatic",
            "Profil distinctiv în trepte · Inspirat din arhitectura mediteraneană · Oțel 0.45–0.60mm, zincat · Lăț. utilă 1085mm · Total 1215mm · Modul 350/400mm · H totală 42mm · 4–5 kg/m² · Pantă min. 8° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgAdriaticE),
        P("bilka-romanic",         SubTigla, "Romanic",
            "Profilată din oțel 0.50–0.60mm, zincat · Lăț. utilă 1020mm · Total 1140mm · H totală 62mm · 4–5 kg/m² · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRomanic),

        // ── Retro Panel ──────────────────────────────────────────────────────
        P("bilka-retro-panel",            SubTigla, "Retro Panel",
            "Panou tablă fălțuită cu îmbinare click · Oțel 0.45–0.60mm, zincat · Lăț. utilă 500mm · Total 542mm · Fal 25mm · 4–5 kg/m² · Lungime 1000–8000mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroPanel),
        P("bilka-retro-panel-plus",       SubTigla, "Retro Panel Plus",
            "Buză pliabilă pe ambele părți · Capac cu închidere în zona suprapunerii · Oțel 0.45–0.60mm · Lăț. utilă 500mm · Total 542mm · Pantă min. 8° · Lungime 1000–7000mm · Opțional Dripstop/Soundcontrol · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroPanelPlus),
        P("bilka-retro-panel-flat",       SubTigla, "Retro Panel Flat",
            "Profil plat cu îmbinare click · Oțel 0.45–0.60mm, zincat · Lăț. utilă 500mm · Total 542mm · Fal 25mm · Lungime 1000–8000mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroPanelFlat),
        P("bilka-retro-panel-plus-flat",  SubTigla, "Retro Panel Plus Flat",
            "Profil plat cu buză pliabilă · Oțel 0.45–0.60mm · Lăț. utilă 500mm · Total 542mm · Opțional Dripstop · Lungime 1000–7000mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroPanelPlusFlat),
        P("bilka-retro-panel-microribs",  SubTigla, "Retro Panel Micro Ribs",
            "Profil cu microstriuri longitudinale · Oțel 0.45–0.60mm, zincat · Lăț. utilă 500mm · Total 542mm · Fal 25mm · Lungime 1000–8000mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroPanelMicro),
        P("bilka-retro-panel-plus-micro", SubTigla, "Retro Panel Plus Micro Ribs",
            "Microstriuri + buză pliabilă pe ambele părți · Oțel 0.45–0.60mm · Lăț. utilă 500mm · Total 542mm · Opțional Soundcontrol · Lungime 1000–7000mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroPanelPlusMicro),
        P("bilka-retro-panel-doubleline", SubTigla, "Retro Panel Plus Double Line",
            "Dublă linie decorativă longitudinală · Oțel 0.45–0.60mm · Lăț. utilă 500mm · Total 542mm · Lungime 1000–7000mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroPanelDblLine),
        P("bilka-retro-duo",             SubTigla, "Retro Duo",
            "Combină estetica Retro Panel cu montajul tip țiglă · Linii longitudinale pentru rigiditate · Oțel 0.45–0.60mm, zincat · Lăț. utilă 1065mm · Total 1100mm · Fal 25mm · 4–5 kg/m² · Lungime 500–7000mm · Pantă min. 10° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroDuo),
        P("bilka-retro-duo-microribs",   SubTigla, "Retro Duo Micro-Ribs",
            "Retro Duo cu microstriuri longitudinale · Oțel 0.45–0.60mm, zincat · Lăț. utilă 1065mm · Total 1100mm · 4–5 kg/m² · Lungime 500–7000mm · Pantă min. 10° · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgRetroPanelMicro),

        // ── Tablă T / S ──────────────────────────────────────────────────────
        P("bilka-tabla-fluita",   SubTigla, "Tablă Fluită DX51",
            "Tablă fălțuită din oțel zincat · Potrivită pentru case, clădiri moderne, structuri atipice · Grosime 0.45–0.60mm · Lăț. utilă 550mm · Total 560mm · Fal 25mm · 4–7 kg/m² · Lungime 1000–7000mm · Garanție culoare 10 ani · Durabilitate 60 ani",
            img: ImgTablaFluita),
        P("bilka-t8",             SubTigla, "T8",
            "Tablă cutată din oțel zincat · Utilizare: fațade, garduri, plafoane, acoperiș · Grosime 0.40–0.60mm · Lăț. utilă 1180mm · Total 1200mm · H cută 8mm · 2–7 kg/m² · Lungime max 7m · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgTablaT8),
        P("bilka-t12",            SubTigla, "T12",
            "Tablă cutată din oțel zincat · Utilizare: fațade, garduri, plafoane · Grosime 0.30–0.40mm · Lăț. utilă 1080mm sau 860mm · H cută 12mm · Lungime max 13.5m · Durabilitate 60 ani",
            img: ImgTablaT8),
        P("bilka-s18-sinus",      SubTigla, "S18 Sinus",
            "Tablă cutată sinus din oțel zincat · Construcții civile, industriale și agricole · Grosime 0.40–0.60mm · Lăț. utilă 1050mm · Total 1100mm · H cută 18mm · 3–7 kg/m² · Lungime max 7m · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgTablaS18),
        P("bilka-t18",            SubTigla, "T18",
            "Tablă cutată din oțel zincat · Utilizare: fațade, garduri, plafoane, acoperiș · Grosime 0.40–0.70mm · Lăț. utilă 1100mm · Total 1150mm · H cută 18mm · 2–7 kg/m² · Durabilitate 60 ani",
            img: ImgTablaT18),
        P("bilka-t35",            SubTigla, "T35",
            "Tablă cutată din oțel zincat · Fațade clădiri comerciale și industriale · Grosime 0.40–0.70mm · Lăț. utilă 1065mm · Total 1085mm · H cută 35mm · 3–12.5 kg/m² · Pantă min. 8° · Lungime max 7m · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgTablaT35),
        P("bilka-t45",            SubTigla, "T45",
            "Tablă cutată din oțel zincat · Hale, centre comerciale, depozite, construcții agricole · Grosime 0.40–0.70mm · Lăț. utilă 980mm · Total 1010mm · H cută 45mm · Pantă min. 8° · Lungime max 7m · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgTablaT45),
        P("bilka-t153",           SubTigla, "T153",
            "Tablă cutată profil înalt din oțel zincat · Construcții industriale cu deschideri mari · Grosime 0.75–1.25mm · Lăț. utilă 840mm · Total 864mm · H totală 153mm · Lungime 2–15m · Durabilitate 60 ani",
            img: ImgTablaT35),
    ];

    // =========================================================================
    // 2. SISTEM PLUVIAL
    // =========================================================================
    static readonly List<Product> PluvialProduse =
    [
        P("bilka-jgheab-150",  SubPluvial, "Jgheab BILKA 150mm",
            "Jgheab de scurgere din oțel zincat dublu-vopsit · Secțiune Ø150mm · Lungime 2/3/4m · Disponibil lucios (13 culori RAL), mat (5 culori RAL) și Magnelis · Garanție 15–20 ani",
            unit: "ml", img: ImgJgheab150),
        P("bilka-jgheab-125",  SubPluvial, "Jgheab BILKA 125mm",
            "Jgheab de scurgere din oțel zincat dublu-vopsit · Secțiune Ø125mm · Lungime 2/3/4m · Disponibil lucios (13 culori RAL), mat (5 culori RAL) și Magnelis · Garanție 15–20 ani",
            unit: "ml", img: ImgJgheab125),
        P("bilka-burlan-100",  SubPluvial, "Burlan BILKA 100mm",
            "Burlan de scurgere din oțel zincat dublu-vopsit · Secțiune Ø100mm · Lungime 3m · Disponibil lucios RAL 3005/3009/3011/6020/7011/7016/8003/8004/8017/8019/9005/9006/9010 · Garanție 15–20 ani",
            unit: "ml", img: ImgPluvialExtra),
        P("bilka-burlan-90",   SubPluvial, "Burlan BILKA 90mm",
            "Burlan de scurgere din oțel zincat dublu-vopsit · Secțiune Ø90mm · Lungime 3m · Mat: RAL 7016/7024/8017/8019/9005 · Magnelis disponibil · Garanție 10–20 ani",
            unit: "ml", img: ImgPluvialExtra),
    ];

    // =========================================================================
    // 3. ACCESORII SISTEM PLUVIAL
    // =========================================================================
    static readonly List<Product> AccPluvialProduse =
    [
        P("bilka-colar-int-150",      SubAccPluvial, "Colar Interior 150mm",         "Unghi 90° · Se montează la colțuri interioare jgheab 150mm",                     unit: "buc", img: ImgAccesoriiGeneric),
        P("bilka-colar-int-125",      SubAccPluvial, "Colar Interior 125mm",         "Unghi 90° · Se montează la colțuri interioare jgheab 125mm",                     unit: "buc", img: ImgAccesoriiGeneric),
        P("bilka-colar-ext-150",      SubAccPluvial, "Colar Exterior 150mm",         "Unghi 90° · Se montează la colțuri exterioare jgheab 150mm",                     unit: "buc", img: ImgAccesoriiGeneric),
        P("bilka-colar-ext-125",      SubAccPluvial, "Colar Exterior 125mm",         "Unghi 90° · Se montează la colțuri exterioare jgheab 125mm",                     unit: "buc", img: ImgAccesoriiGeneric),
        P("bilka-imbinare-jgheab",    SubAccPluvial, "Element Îmbinare Jgheab",      "Îmbinare două tronsoane de jgheab · Disponibil pentru 125mm și 150mm",           unit: "buc", img: ImgAccesoriiGeneric),
        P("bilka-capac-jgheab",       SubAccPluvial, "Capac Jgheab",                 "Închide capătul jgheabului · Disponibil pentru 125mm și 150mm",                  unit: "buc", img: ImgAccesoriiGeneric),
        P("bilka-carlig-tablita",     SubAccPluvial, "Cârlig cu Tăbliță 150mm",      "Lungime 300mm · Fixare jgheab 150mm · Montat înainte de astereal",               unit: "buc", img: ImgCarlig160),
        P("bilka-carlig-210",         SubAccPluvial, "Cârlig 210",                   "Lungime 210mm · Disponibil pentru Ø125mm și Ø150mm · Prindere standard",         unit: "buc", img: ImgCarlig210),
        P("bilka-carlig-rasucit",     SubAccPluvial, "Cârlig Răsucit",               "Pentru streșini dificile · Disponibil Ø125mm și Ø150mm",                         unit: "buc", img: ImgCarligRasucit),
        P("bilka-carlig-160",         SubAccPluvial, "Cârlig 160",                   "Lungime 160mm · Disponibil pentru Ø125mm și Ø150mm",                             unit: "buc", img: ImgCarlig160),
        P("bilka-carlig-combi",       SubAccPluvial, "Cârlig Combi",                 "Reglabil lateral · Disponibil Ø125mm și Ø150mm",                                 unit: "buc", img: ImgCarligCombi),
        P("bilka-carlig-reglabil",    SubAccPluvial, "Cârlig Reglabil",              "Unghi reglabil pentru streșini inclinate · Disponibil Ø125mm și Ø150mm",         unit: "buc", img: ImgCarligReglabil),
        P("bilka-brida-jgheab",       SubAccPluvial, "Bridă Jgheab",                 "Fixare suplimentară jgheab · Lungime 210mm · Disponibil Ø125mm și Ø150mm",       unit: "buc", img: ImgBridaJgheab),
        P("bilka-racord-150-100",     SubAccPluvial, "Racord Jgheab-Burlan 150/100", "Legătura jgheab Ø150mm cu burlan Ø100mm",                                        unit: "buc", img: ImgPluvialExtra),
        P("bilka-racord-125-90",      SubAccPluvial, "Racord Jgheab-Burlan 125/90",  "Legătura jgheab Ø125mm cu burlan Ø90mm",                                         unit: "buc", img: ImgPluvialExtra),
        P("bilka-cot-60-100",         SubAccPluvial, "Cot 60° 100mm",                "Deviere burlan Ø100mm · Unghi 60°",                                               unit: "buc", img: ImgPluvialExtra),
        P("bilka-cot-60-90",          SubAccPluvial, "Cot 60° 90mm",                 "Deviere burlan Ø90mm · Unghi 60°",                                                unit: "buc", img: ImgPluvialExtra),
        P("bilka-prelungitor-100",    SubAccPluvial, "Prelungitor Burlan 100mm",      "Lungime 1000mm · Extindere burlan Ø100mm",                                        unit: "buc", img: ImgPluvialExtra),
        P("bilka-prelungitor-90",     SubAccPluvial, "Prelungitor Burlan 90mm",       "Lungime 1000mm · Extindere burlan Ø90mm",                                         unit: "buc", img: ImgPluvialExtra),
        P("bilka-colier-100",         SubAccPluvial, "Colier Burlan 100mm",           "Fixare burlan Ø100mm de perete",                                                  unit: "buc", img: ImgPluvialExtra),
        P("bilka-colier-90",          SubAccPluvial, "Colier Burlan 90mm",            "Fixare burlan Ø90mm de perete",                                                   unit: "buc", img: ImgPluvialExtra),
        P("bilka-brara-100",          SubAccPluvial, "Brară Burlan 100mm",            "Fixare suplimentară burlan Ø100mm",                                               unit: "buc", img: ImgPluvialExtra),
        P("bilka-brara-90",           SubAccPluvial, "Brară Burlan 90mm",             "Fixare suplimentară burlan Ø90mm",                                                unit: "buc", img: ImgPluvialExtra),
        P("bilka-palnie-100",         SubAccPluvial, "Pâlnie 100mm",                  "Colectare apă pluvială · Burlan Ø100mm",                                          unit: "buc", img: ImgPluvialExtra),
        P("bilka-palnie-90",          SubAccPluvial, "Pâlnie 90mm",                   "Colectare apă pluvială · Burlan Ø90mm",                                           unit: "buc", img: ImgPluvialExtra),
        P("bilka-ramificatie",        SubAccPluvial, "Ramificație Burlan",             "Derivare burlan pe două direcții",                                                unit: "buc", img: ImgPluvialExtra),
        P("bilka-derivatie-evac",     SubAccPluvial, "Derivație Evacuare",             "Direcționare apă la baza burlanu",                                                unit: "buc", img: ImgPluvialExtra),
        P("bilka-cot-evacuare",       SubAccPluvial, "Cot Evacuare",                   "Finalizare burlan la sol · Disponibil Ø100mm și Ø90mm",                           unit: "buc", img: ImgPluvialExtra),
    ];

    // =========================================================================
    // 4. ACCESORII ȚIGLĂ METALICĂ (+ Accesorii Retro Panel)
    // =========================================================================
    static readonly List<Product> AccTiglaProduse =
    [
        // ── Accesorii Țiglă Metalică ─────────────────────────────────────────
        P("bilka-coama-mare",          SubAccTigla, "Coamă Mare Semirotundă",
            "Închide acoperișul la intersecția a două ape · Protecție împotriva infiltrațiilor",        img: ImgCoamaMare),
        P("bilka-coama-mica",          SubAccTigla, "Coamă Mică Semirotundă",
            "Alternativă coamă mare · Acoperiș cu o singură apă",                                       img: ImgCoamaMica),
        P("bilka-inchidere-coama",     SubAccTigla, "Închidere Coamă",
            "Etanșare capete coamă · Împiedică accesul păsărilor și insectelor",                        img: ImgInchidereCoama),
        P("bilka-capac-coama",         SubAccTigla, "Capac Coamă",
            "Etanșare și protecție antipăsări la capătul coamei",                                       img: ImgCapacCoama),
        P("bilka-dolie",               SubAccTigla, "Dolie",
            "Sub învelitoare la intersecția a două ape · Dirijează apa spre sistemul pluvial",          img: ImgDolie),
        P("bilka-bordura-streasina",   SubAccTigla, "Bordură Streașină",
            "Legătura cu sistemul de drenaj · Permite scurgerea apei în jgheab",                        img: ImgBorduraStreasina),
        P("bilka-bordura-perete",      SubAccTigla, "Bordură la Perete",
            "Intersecție ape cu pereți calcan · Împiedică infiltrațiile",                               img: ImgBorduraPerete),
        P("bilka-bordura-fronton",     SubAccTigla, "Bordură Fronton",
            "Închide acoperișul lateral · Se montează după fixarea plăcilor",                           img: ImgBorduraFronton),
        P("bilka-bordura-fronton-sub", SubAccTigla, "Bordură Fronton Sub Țiglă",
            "Închide acoperișul lateral · Se montează înainte de fixarea plăcilor",                     img: ImgBorduraFronton),
        P("bilka-fixare-zid",          SubAccTigla, "Fixare Plăci la Zid",
            "Intersecția unei ape cu un zid vertical · Împiedică infiltrațiile",                        img: ImgFixareZid),
        P("bilka-rupere-panta-conv",   SubAccTigla, "Rupere Pantă Convexă",
            "Utilizat unde apa acoperișului își modifică panta în sus",                                 img: ImgRuperePantaConv),
        P("bilka-rupere-panta-conc",   SubAccTigla, "Rupere Pantă Concavă",
            "Utilizat unde apa acoperișului își modifică panta în jos",                                 img: ImgRuperePantaConc),
        P("bilka-paravant",            SubAccTigla, "Paravânt",
            "Montaj lateral acoperiș · Protecție structură împotriva ploii și vântului",               img: ImgParavant),
        P("bilka-banda-etans-univ",    SubAccTigla, "Bandă Etanșare Universală",
            "Se aplică pe dolie și sub coamă · Rol de etanșare",                                        img: ImgCoamaMare),
        P("bilka-banda-etans-prof",    SubAccTigla, "Bandă Etanșare Profilată",
            "Profilată pe forma modelului de învelitoare · Se aplică perfect sub coamă",               img: ImgCoamaMare),
        P("bilka-opritor-zapada",      SubAccTigla, "Opritor Zăpadă",
            "Previne alunecările bruște ale maselor de zăpadă de pe acoperiș",                         img: ImgOpritorZapada),
        P("bilka-opritor-zapada-omega",SubAccTigla, "Opritor Zăpadă Omega",
            "Profil omega · Alternativă opritor zăpadă convențional",                                   img: ImgOpritorZapadaOmega),
        P("bilka-set-cos-fata",        SubAccTigla, "Set Coș Fum Față",
            "La baza coșului · Împiedică infiltrațiile pe lângă coș",                                   img: ImgSetCosFum),
        P("bilka-set-cos-lateral",     SubAccTigla, "Set Coș Fum Lateral",
            "Montaj lateral coș de fum · Etanșare completă",                                            img: ImgSetCosFum),
        P("bilka-set-cos-spate",       SubAccTigla, "Set Coș Fum Spate",
            "Montaj spate coș de fum · Etanșare completă",                                              img: ImgSetCosFum),
        P("bilka-colector-fronton",    SubAccTigla, "Colector Fronton",
            "Evită infiltrările când streașina nu e perpendiculară cu frontonu",                        img: ImgColectorFronton),
        P("bilka-banda-bituminoasa",   SubAccTigla, "Bandă Bituminoasă",
            "Bandă flexibilă auto-adezivă · Hidroizolare și protecție antiumezeală",                   img: ImgBandaBituminoasa),
        P("bilka-holurub-tigla",       SubAccTigla, "Holurub Țiglă",
            "Fixează plăcile și accesoriile pe șipcă · Diverse lungimi · Disponibil în culori RAL",    img: ImgAccesoriiGeneric),

        // ── Accesorii Retro Panel ────────────────────────────────────────────
        P("bilka-coama-retro",         SubAccTigla, "Coamă Retro",
            "Închide Retro Panel la intersecția a două ape",                                            img: ImgCoamaRetro),
        P("bilka-semicoama-retro",     SubAccTigla, "Semicoamă Retro",
            "Retro Panel cu o singură apă · Împiedică infiltrațiile",                                   img: ImgSemicoamaRetro),
        P("bilka-suport-coama",        SubAccTigla, "Suport Coamă Retro",
            "Sub coama unghiulară · Facilitează și maschează prinderea",                               img: ImgSuportCoamaRetro),
        P("bilka-dolie-retro",         SubAccTigla, "Dolie Retro Panel",
            "Intersecție două ape Retro Panel · Dirijează apa spre pluvial",                           img: ImgDolieRetro),
        P("bilka-bordura-str-mare",    SubAccTigla, "Bordură Streașină Mare Retro",
            "Legătura cu sistemul de drenaj · Retro Panel",                                             img: ImgBorduraStreasRetro),
        P("bilka-bordura-str-mica",    SubAccTigla, "Bordură Streașină Mică Retro",
            "Alternativă bordură streașină pentru Retro Panel",                                         img: ImgBorduraStreasRetro),
        P("bilka-elem-suprap-mare",    SubAccTigla, "Element Suprapunere Mare",
            "Îmbinare Retro Panel la ruperea pantei",                                                   img: ImgRetroPanel),
        P("bilka-elem-suprap-mic",     SubAccTigla, "Element Suprapunere Mic",
            "Îmbinare două foi Retro Panel pe lungime",                                                 img: ImgRetroPanel),
        P("bilka-bordura-perete-lat",  SubAccTigla, "Bordură Perete Lateral Retro",
            "Intersecție Retro Panel cu pereți calcan",                                                 img: ImgBorduraPereteLatRetro),
        P("bilka-bordura-perete-or",   SubAccTigla, "Bordură Perete Orizontal Retro",
            "Intersecție orizontală Retro Panel cu perete",                                             img: ImgBorduraPereteOrRetro),
        P("bilka-bordura-fronton-ret", SubAccTigla, "Bordură Fronton Retro",
            "Închide lateral acoperișul Retro Panel",                                                   img: ImgBorduraFrontonRetro),
        P("bilka-banda-butilic",       SubAccTigla, "Bandă Butilică",
            "Bandă flexibilă auto-adezivă · Hidroizolare Retro Panel",                                 img: ImgBandaBituminoasa),
    ];

    // =========================================================================
    // 5. ACCESORII AUXILIARE
    // =========================================================================
    static readonly List<Product> AccAuxiliareProduse =
    [
        P("bilka-piepten-streasina",  SubAccAuxiliare, "Pieptăn Streașină",
            "Lungime 1m · Culoare maro · Ventilare acoperiș și protecție antipăsări/insecte",              img: ImgBorduraStreasina),
        P("bilka-piepten-aerisire",   SubAccAuxiliare, "Pieptăn Aerisire cu Ventilație",
            "Lungime 1m · Culoare maro · Permite intrarea aerului și blochează accesul păsărilor",         img: ImgBorduraStreasina),
        P("bilka-banda-antipasari",   SubAccAuxiliare, "Bandă Anti-Păsări",
            "Suport metalic · Lungime 1000mm · Împiedică formarea cuiburilor pe acoperiș",                 img: ImgOpritorZapada),
        P("bilka-banda-aerisire-str", SubAccAuxiliare, "Bandă Aerisire Streașină",
            "Lungime 1.4m · Ø10mm · Culoare maro · Permite intrarea aerului și blochează insectele",      img: ImgBorduraStreasina),
        P("bilka-banda-coama",        SubAccAuxiliare, "Bandă de Coamă",
            "Bandă rigidă permeabilă vapori · 310mm × 50mm · Gri RAL7024, Maro RAL8017, Negru RAL9005",   img: ImgCoamaMare),
        P("bilka-sisteme-fixare",     SubAccAuxiliare, "Sisteme de Fixare (Holuruburi)",
            "Ø4–19 până la Ø5.5×250 · Metal pe metal, metal pe lemn · Disponibil în culori RAL",          img: ImgAccesoriiGeneric),
        P("bilka-spray-retus",        SubAccAuxiliare, "Spray Retuș",
            "Vopsea retușare zone tăiate sau zgâriate · Menține nuanța uniformă · Toate culorile BILKA",  img: ImgAccesoriiGeneric),
        P("bilka-corector",           SubAccAuxiliare, "Corector",
            "Vopsea de retuș în culoarea tablei · Zone tăiate sau zgâriate · Toate nuanțele BILKA",       img: ImgAccesoriiGeneric),
        P("bilka-mastic-premium",     SubAccAuxiliare, "Mastic Etanșare Premium",
            "Hybrid Polymer cu zinc · Prindere rigidă pe toate suprafețele · Rezistă la intemperii",      img: ImgAccesoriiGeneric),
        P("bilka-mastic-universal",   SubAccAuxiliare, "Mastic Etanșare Universal",
            "Silicon pentru etanșare acoperiș și sistem pluvial · Rezistă la intemperii",                 img: ImgAccesoriiGeneric),
    ];

    // =========================================================================
    // ȘIPCĂ METALICĂ DE GARD
    // =========================================================================
    static readonly List<Product> SipcaGardProduse =
    [
        P("bilka-berna", "", "Berna",
            "Design elegant cu linii bine definite · Oțel zincat protejat cu poliester · Lăț. 105mm · Grosime 0.40–0.50mm · Lungime 0.8–2.5m · Capăt rotund sau drept · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgSipcaBerna),
        P("bilka-sofia", "", "Sofia",
            "Design modern cu profil distinct · Rezistență ridicată la coroziune, ploaie, vânt · Oțel zincat protejat cu poliester · Lăț. 106mm · Grosime 0.40–0.50mm · Lungime 0.8–2.5m · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgSipcaSofia),
        P("bilka-haga",  "", "Haga",
            "Alternativă modernă pentru șipcile de gard tradiționale din lemn · Oțel zincat protejat cu poliester · Lăț. 110mm · Grosime 0.40–0.50mm · Lungime 0.8–2.5m · Capăt rotund sau drept · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgSipcaHaga),
        P("bilka-oslo",  "", "Oslo",
            "Design minimalist · Aspect natural cu textura Wood disponibilă · Rezistent UV și intemperii · Oțel zincat protejat cu poliester · Lăț. 92.9mm · Grosime 0.40–0.50mm · Lungime 0.8–2.5m · Garanție culoare 5 ani · Durabilitate 60 ani",
            img: ImgSipcaOslo),
    ];

    // =========================================================================
    // FOLII & MEMBRANE
    // =========================================================================
    static readonly List<Product> FoliiProduse =
    [
        P("bilka-folie-95",      "Folie Difuzie", "Folie BILKA 95g",
            "Folie difuzie economică tristrat · Nu necesită canal ventilație între folie și termoizolație · Sd 0.02m · -30/+80°C",
            unit: "mp", img: ImgFolieAnticondens),
        P("bilka-folie-120",     "Folie Difuzie", "Folie BILKA 120g",
            "Folie difuzie · Acoperiș simplu ventilat · Montaj direct pe cpriori · Pantă >25° · Sd 0.02m",
            unit: "mp", img: ImgFolieAnticondens),
        P("bilka-folie-140",     "Folie Difuzie", "Folie BILKA 140g",
            "Folie difuzie modernă · Fără canal ventilație necesar · Eficiență termoizolație mărită · Sd 0.02m",
            unit: "mp", img: ImgFolieAnticondens),
        P("bilka-folie-150",     "Folie Difuzie", "Folie BILKA 150g",
            "Folie difuzie · Permeabilă vapori · Evacuare apă de suprafață · Sd 0.02m · -30/+80°C",
            unit: "mp", img: ImgFolieAnticondens),
        P("bilka-folie-180",     "Folie Difuzie", "Folie BILKA 180g",
            "Membrană deschisă difuziune · Complet impermeabilă · Barieră vânt · Sd 0.02m · -30/+80°C",
            unit: "mp", img: ImgFolieAnticondens),
        P("bilka-folie-200",     "Folie Difuzie", "Folie BILKA 200g",
            "Membrană impermeabilă · Acoperiș ventilat și neventilat · Permeabilă vapori · Sd 0.04m",
            unit: "mp", img: ImgFolieAnticondens),
        P("bilka-folie-antidrop","Folie Difuzie", "Folie BILKA AntiDrop 100",
            "100g/m² · Control vapori · Acoperiș nemansardat · Sd 8m · Rezistență UV 4 luni · Montaj liber pe cpriori",
            unit: "mp", img: ImgFolieAntiDrop),
        P("bilka-alu-90",  "Folie Termoreflexivă", "BILKA ALU 90",
            "90g/m² · Barieră vapori și vânt · Strat metalizat termoreflexiv · Previne pierderi căldură · Sd 50m · -30/+70°C",
            unit: "mp", img: ImgFolieAlu90),
        P("bilka-alu-150", "Folie Termoreflexivă", "BILKA ALU 150",
            "150g/m² · Barieră vapori și vânt · Strat metalizat termoreflexiv · Rezistență rupere 150N · Sd 70m · -30/+70°C",
            unit: "mp", img: ImgFolieAlu150),
    ];

    // ── Helper factory ────────────────────────────────────────────────────────
    static Product P(string id, string subcategory, string name, string description,
                     string unit = "mp", decimal price = 0m, string img = "") => new()
    {
        Id          = id,
        CategoryId  = id.StartsWith("bilka-sipca") ? IdSipcaGard
                    : id.StartsWith("bilka-folie") || id.StartsWith("bilka-alu") ? IdFolii
                    : IdSistemeAcoperis,
        Name        = name,
        Subcategory = subcategory,
        Description = description,
        Price       = price,
        Unit        = unit,
        ImageUrl    = img,
        IsAvailable = true,
    };
}
