using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Enums;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Helpers;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;

namespace PlintirioXalionV2.UI.ViewModels;

public class NeaKatagrafiViewModel : BaseViewModel
{
    private readonly IPelatisService _pelatisService;
    private readonly IParaggeliaService _paraggeliaService;
    private readonly IKatagrafiService _katagrafiService;

    private readonly List<Pelatis> _allPelates = new();

    private string _searchText = string.Empty;
    private Pelatis? _selectedPelatis;

    private TyposKatagrafis _selectedTypos =
        TyposKatagrafis.Paralavi;

    private EnergiParaggeliaItem? _selectedParaggelia;

    private DateTime? _zitoumeniImerominia;
    private string _zitoumeniOraText = string.Empty;

    private string _enallaktikiPerioxi = string.Empty;
    private string _enallaktikiDiefthinsi = string.Empty;
    private bool _theleiApodeixi;
    private string _sxolio = string.Empty;

    public ObservableCollection<Pelatis> SearchResults { get; }
        = new();

    public ObservableCollection<EnergiParaggeliaItem>
        EnergesParaggelies
    { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (!SetProperty(ref _searchText, value))
                return;

            ApplyCustomerFilter();
        }
    }

    public Pelatis? SelectedPelatis
    {
        get => _selectedPelatis;
        set
        {
            if (!SetProperty(ref _selectedPelatis, value))
                return;

            LoadCustomerOrders();

            OnPropertyChanged(nameof(ExeiEpilegeiPelati));
            OnPropertyChanged(nameof(PelatisTitle));
            OnPropertyChanged(nameof(PelatisDetails));
        }
    }

    public TyposKatagrafis SelectedTypos
    {
        get => _selectedTypos;
        set
        {
            if (!SetProperty(ref _selectedTypos, value))
                return;

            OnPropertyChanged(nameof(EinaiParalavi));
            OnPropertyChanged(nameof(EinaiParadosi));

            if (EinaiParalavi)
            {
                SelectedParaggelia = null;
            }
            else
            {
                SelectedParaggelia =
                    EnergesParaggelies.FirstOrDefault();
            }
        }
    }

    public bool EinaiParalavi =>
        SelectedTypos == TyposKatagrafis.Paralavi;

    public bool EinaiParadosi =>
        SelectedTypos == TyposKatagrafis.Paradosi;

    public bool ExeiEpilegeiPelati =>
        SelectedPelatis != null;

    public EnergiParaggeliaItem? SelectedParaggelia
    {
        get => _selectedParaggelia;
        set => SetProperty(ref _selectedParaggelia, value);
    }

    public DateTime? ZitoumeniImerominia
    {
        get => _zitoumeniImerominia;
        set => SetProperty(ref _zitoumeniImerominia, value);
    }

    public string ZitoumeniOraText
    {
        get => _zitoumeniOraText;
        set => SetProperty(ref _zitoumeniOraText, value);
    }

    public string EnallaktikiPerioxi
    {
        get => _enallaktikiPerioxi;
        set => SetProperty(ref _enallaktikiPerioxi, value);
    }

    public string EnallaktikiDiefthinsi
    {
        get => _enallaktikiDiefthinsi;
        set => SetProperty(ref _enallaktikiDiefthinsi, value);
    }

    public bool TheleiApodeixi
    {
        get => _theleiApodeixi;
        set => SetProperty(ref _theleiApodeixi, value);
    }

    public string Sxolio
    {
        get => _sxolio;
        set => SetProperty(ref _sxolio, value);
    }

    public string PelatisTitle =>
        SelectedPelatis?.Onomateponymo ?? string.Empty;

    public string PelatisDetails
    {
        get
        {
            if (SelectedPelatis == null)
                return string.Empty;

            string area = string.Join(
                " — ",
                new[]
                {
                    SelectedPelatis.Perioxi,
                    SelectedPelatis.Diefthinsi
                }
                .Where(x => !string.IsNullOrWhiteSpace(x)));

            return string.IsNullOrWhiteSpace(area)
                ? SelectedPelatis.Tilefono1
                : $"{SelectedPelatis.Tilefono1} — {area}";
        }
    }

    public ICommand SelectParalaviCommand { get; }

    public ICommand SelectParadosiCommand { get; }

    public ICommand SaveCommand { get; }

    public event Action<bool?>? RequestClose;

    public NeaKatagrafiViewModel(
        IPelatisService pelatisService,
        IParaggeliaService paraggeliaService,
        IKatagrafiService katagrafiService)
    {
        _pelatisService = pelatisService;
        _paraggeliaService = paraggeliaService;
        _katagrafiService = katagrafiService;

        _allPelates.AddRange(
            _pelatisService.GetAllActive());

        foreach (var pelatis in _allPelates.Take(20))
        {
            SearchResults.Add(pelatis);
        }

        SelectParalaviCommand =
            new RelayCommand(
                _ => SelectedTypos =
                    TyposKatagrafis.Paralavi);

        SelectParadosiCommand =
            new RelayCommand(
                _ => SelectedTypos =
                    TyposKatagrafis.Paradosi);

        SaveCommand =
            new RelayCommand(_ => Save());
    }

    private void ApplyCustomerFilter()
    {
        string term =
            SearchTextHelper.Normalize(SearchText);

        var results = string.IsNullOrWhiteSpace(term)
            ? _allPelates.Take(20)
            : _allPelates
                .Where(p =>
                    SearchTextHelper
                        .Normalize(p.Onomateponymo)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(p.Tilefono1)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(p.Tilefono2)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(p.Perioxi)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(p.Diefthinsi)
                        .Contains(term))
                .Take(30);

        SearchResults.Clear();

        foreach (var pelatis in results)
        {
            SearchResults.Add(pelatis);
        }
    }

    private void LoadCustomerOrders()
    {
        EnergesParaggelies.Clear();
        SelectedParaggelia = null;

        if (SelectedPelatis == null)
            return;

        foreach (var paraggelia in
                 _paraggeliaService.GetActiveByPelatis(
                     SelectedPelatis.PelatisId))
        {
            EnergesParaggelies.Add(paraggelia);
        }

        if (EinaiParadosi)
        {
            SelectedParaggelia =
                EnergesParaggelies.FirstOrDefault();
        }
    }

    private void Save()
    {
        if (SelectedPelatis == null)
        {
            MessageBox.Show(
                "Επίλεξε πρώτα έναν πελάτη.",
                "Νέα καταχώρηση",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        if (EinaiParadosi &&
            SelectedParaggelia == null)
        {
            MessageBox.Show(
                "Για παράδοση επίλεξε την παραγγελία που θα παραδοθεί.",
                "Νέα καταχώρηση",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        TimeOnly? zitoumeniOra = ParseTime(
            ZitoumeniOraText);

        if (!string.IsNullOrWhiteSpace(ZitoumeniOraText) &&
            zitoumeniOra == null)
        {
            MessageBox.Show(
                "Η ώρα πρέπει να έχει μορφή όπως 12:00.",
                "Νέα καταχώρηση",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var katagrafi = new Katagrafi
        {
            PelatisId = SelectedPelatis.PelatisId,

            ParaggeliaId = EinaiParadosi
                ? SelectedParaggelia?.ParaggeliaId
                : null,

            TyposKatagrafis = SelectedTypos,

            ImerominiaKlisis = DateTime.Now,

            ZitoumeniImerominia =
                ZitoumeniImerominia.HasValue
                    ? DateOnly.FromDateTime(
                        ZitoumeniImerominia.Value)
                    : null,

            ZitoumeniOra = zitoumeniOra,

            EnallaktikiPerioxi =
                CleanOptional(EnallaktikiPerioxi),

            EnallaktikiDiefthinsi =
                CleanOptional(EnallaktikiDiefthinsi),

            TheleiApodeixi = TheleiApodeixi,

            Sxolio = CleanOptional(Sxolio),

            Katastasi =
                KatastasiKatagrafis.Ekkremis,

            CreatedAt = DateTime.Now
        };

        try
        {
            _katagrafiService.Add(katagrafi);

            RequestClose?.Invoke(true);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η καταχώρηση δεν αποθηκεύτηκε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private static TimeOnly? ParseTime(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        string[] formats =
        {
            "H:mm",
            "HH:mm"
        };

        return TimeOnly.TryParseExact(
            value.Trim(),
            formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out TimeOnly time)
            ? time
            : null;
    }

    private static string? CleanOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}