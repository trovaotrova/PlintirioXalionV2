using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Helpers;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;
using PlintirioXalionV2.UI.Views;

namespace PlintirioXalionV2.UI.ViewModels;

public class PelatisHistoryViewModel : BaseViewModel
{
    private readonly IPelatisService _pelatisService;
    private readonly IParaggeliaService _paraggeliaService;
    private readonly int _pelatisId;

    private readonly List<PelatisParaggeliaItem>
        _allParaggelies = new();

    private readonly List<KatagrafiHistoryItem>
        _allKatagrafes = new();

    private string _searchText = string.Empty;
    private PelatisParaggeliaItem?
        _selectedParaggelia;

    public ObservableCollection<PelatisParaggeliaItem>
        Paraggelies
    { get; } = new();

    public ObservableCollection<KatagrafiHistoryItem>
        Katagrafes
    { get; } = new();

    public string Onomateponymo { get; private set; }
        = string.Empty;

    public decimal SynolikiOfili { get; private set; }

    public decimal SynolikesPliromes { get; private set; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (!SetProperty(ref _searchText, value))
                return;

            ApplyFilter();
        }
    }

    public PelatisParaggeliaItem?
        SelectedParaggelia
    {
        get => _selectedParaggelia;
        set
        {
            if (!SetProperty(
                    ref _selectedParaggelia,
                    value))
            {
                return;
            }

            CommandManager
                .InvalidateRequerySuggested();
        }
    }

    public ICommand RefreshCommand { get; }

    public ICommand OrderDetailsCommand { get; }

    public PelatisHistoryViewModel(
        IPelatisService pelatisService,
        IParaggeliaService paraggeliaService,
        int pelatisId)
    {
        _pelatisService = pelatisService;
        _paraggeliaService = paraggeliaService;
        _pelatisId = pelatisId;

        RefreshCommand =
            new RelayCommand(_ => Load());

        OrderDetailsCommand =
            new RelayCommand(
                _ => OpenOrderDetails(),
                _ => SelectedParaggelia != null);

        Load();
    }

    private void Load()
    {
        try
        {
            var history =
                _pelatisService.GetHistory(
                    _pelatisId);

            if (history == null)
            {
                MessageBox.Show(
                    "Ο πελάτης δεν βρέθηκε.",
                    "Ιστορικό πελάτη",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            Onomateponymo =
                history.Onomateponymo;

            SynolikiOfili =
                history.SynolikiOfili;

            SynolikesPliromes =
                history.SynolikesPliromes;

            OnPropertyChanged(
                nameof(Onomateponymo));

            OnPropertyChanged(
                nameof(SynolikiOfili));

            OnPropertyChanged(
                nameof(SynolikesPliromes));

            _allParaggelies.Clear();
            _allParaggelies.AddRange(
                history.Paraggelies);

            _allKatagrafes.Clear();
            _allKatagrafes.AddRange(
                history.Katagrafes);

            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση του ιστορικού πελάτη.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ApplyFilter()
    {
        string term =
            SearchTextHelper.Normalize(
                SearchText);

        var filteredParaggelies =
            string.IsNullOrWhiteSpace(term)
                ? _allParaggelies
                : _allParaggelies.Where(x =>
                    SearchTextHelper
                        .Normalize(
                            x.KodikosXalion)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(
                            x.KatastasiProvoli)
                        .Contains(term));

        var filteredKatagrafes =
            string.IsNullOrWhiteSpace(term)
                ? _allKatagrafes
                : _allKatagrafes.Where(x =>
                    SearchTextHelper
                        .Normalize(
                            x.KodikosKaiXalia)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(
                            x.Sxolio)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(
                            x.SxolioOloklirosis)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(
                            x.KatastasiProvoli)
                        .Contains(term));

        Paraggelies.Clear();

        foreach (var item in
                 filteredParaggelies)
        {
            Paraggelies.Add(item);
        }

        Katagrafes.Clear();

        foreach (var item in
                 filteredKatagrafes)
        {
            Katagrafes.Add(item);
        }
    }

    private void OpenOrderDetails()
    {
        if (SelectedParaggelia == null)
            return;

        var viewModel =
            new ParaggeliaDetailsViewModel(
                _paraggeliaService,
                SelectedParaggelia
                    .ParaggeliaId);

        var window =
            new ParaggeliaDetailsWindow(
                viewModel)
            {
                Owner =
                    Application.Current.MainWindow
            };

        window.ShowDialog();
    }
}