using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Helpers;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;

namespace PlintirioXalionV2.UI.ViewModels;

public class KatagrafesViewModel : BaseViewModel
{
    private readonly IDromologioService _dromologioService;
    private readonly IKatagrafiService _katagrafiService;

    private readonly List<KatagrafiListItem> _allKatagrafes = new();

    private string _searchText = string.Empty;
    private KatagrafiListItem? _selectedKatagrafi;

    public ObservableCollection<KatagrafiListItem> Katagrafes { get; }
        = new();
    private DateTime? _imerominiaDromologiou = DateTime.Today;

    public DateTime? ImerominiaDromologiou
    {
        get => _imerominiaDromologiou;
        set => SetProperty(
            ref _imerominiaDromologiou,
            value);
    }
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

    public KatagrafiListItem? SelectedKatagrafi
    {
        get => _selectedKatagrafi;
        set
        {
            if (!SetProperty(ref _selectedKatagrafi, value))
                return;

            CommandManager.InvalidateRequerySuggested();
        }
    }

    public int KatagrafesCount => Katagrafes.Count;
    public ICommand TransferToRouteCommand { get; }
    public ICommand RefreshCommand { get; }

    public ICommand CancelCommand { get; }

    public KatagrafesViewModel(
     IKatagrafiService katagrafiService,
     IDromologioService dromologioService)
    {
        _katagrafiService = katagrafiService;
        _dromologioService = dromologioService;

        RefreshCommand =
            new RelayCommand(_ => LoadKatagrafes());

        CancelCommand =
            new RelayCommand(
                _ => CancelSelected(),
                _ => SelectedKatagrafi != null);

        TransferToRouteCommand =
            new RelayCommand(
                _ => TransferSelectedToRoute());

        LoadKatagrafes();
    }

    public void LoadKatagrafes()
    {
        try
        {
            _allKatagrafes.Clear();

            _allKatagrafes.AddRange(
                _katagrafiService.GetActiveForList());

            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση των καταχωρήσεων.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void TransferSelectedToRoute()
    {
        var selectedIds = Katagrafes
            .Where(x => x.IsSelected)
            .Select(x => x.KatagrafiId)
            .ToList();

        if (selectedIds.Count == 0)
        {
            MessageBox.Show(
                "Επίλεξε τουλάχιστον μία καταχώρηση.",
                "Μεταφορά στο δρομολόγιο",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        if (!ImerominiaDromologiou.HasValue)
        {
            MessageBox.Show(
                "Επίλεξε ημερομηνία δρομολογίου.",
                "Μεταφορά στο δρομολόγιο",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        try
        {
            DateOnly date = DateOnly.FromDateTime(
                ImerominiaDromologiou.Value);

            _dromologioService.AddKatagrafesToDate(
                date,
                selectedIds);

            MessageBox.Show(
                $"{selectedIds.Count} καταχωρήσεις μεταφέρθηκαν στο δρομολόγιο της {date:dd/MM/yyyy}.",
                "Δρομολόγιο",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            LoadKatagrafes();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η μεταφορά απέτυχε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ApplyFilter()
    {
        string term =
            SearchTextHelper.Normalize(SearchText);

        IEnumerable<KatagrafiListItem> filtered =
            string.IsNullOrWhiteSpace(term)
                ? _allKatagrafes
                : _allKatagrafes.Where(x =>
                    SearchTextHelper
                        .Normalize(x.Pelatis)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(x.Tilefono)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(x.Perioxi)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(x.KodikosXalion)
                        .Contains(term)
                    ||
                    SearchTextHelper
                        .Normalize(x.Sxolio)
                        .Contains(term));

        Katagrafes.Clear();

        foreach (var katagrafi in filtered)
        {
            Katagrafes.Add(katagrafi);
        }

        OnPropertyChanged(nameof(KatagrafesCount));
    }

    private void CancelSelected()
    {
        if (SelectedKatagrafi == null)
            return;

        var result = MessageBox.Show(
            $"Να ακυρωθεί η καταχώρηση του πελάτη \"{SelectedKatagrafi.Pelatis}\";",
            "Ακύρωση καταχώρησης",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            _katagrafiService.Cancel(
                SelectedKatagrafi.KatagrafiId);

            SelectedKatagrafi = null;

            LoadKatagrafes();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η ακύρωση απέτυχε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}