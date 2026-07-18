using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Helpers;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;

namespace PlintirioXalionV2.UI.ViewModels;

public class IstorikoViewModel : BaseViewModel
{
    private readonly IKatagrafiService _katagrafiService;

    private readonly List<KatagrafiHistoryItem> _allItems = new();

    private string _searchText = string.Empty;
    private DateTime? _apo = DateTime.Today.AddMonths(-1);
    private DateTime? _eos = DateTime.Today;

    public ObservableCollection<KatagrafiHistoryItem> Items { get; }
        = new();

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

    public DateTime? Apo
    {
        get => _apo;
        set => SetProperty(ref _apo, value);
    }

    public DateTime? Eos
    {
        get => _eos;
        set => SetProperty(ref _eos, value);
    }

    public int Count => Items.Count;

    public ICommand LoadCommand { get; }

    public ICommand DeleteSelectedCommand { get; }

    public IstorikoViewModel(
        IKatagrafiService katagrafiService)
    {
        _katagrafiService = katagrafiService;

        LoadCommand =
            new RelayCommand(_ => LoadHistory());

        DeleteSelectedCommand =
            new RelayCommand(_ => DeleteSelected());

        LoadHistory();
    }

    private void LoadHistory()
    {
        try
        {
            _allItems.Clear();

            _allItems.AddRange(
                _katagrafiService.GetHistory(Apo, Eos));

            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση του ιστορικού.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ApplyFilter()
    {
        string term =
            SearchTextHelper.Normalize(SearchText);

        IEnumerable<KatagrafiHistoryItem> filtered =
            string.IsNullOrWhiteSpace(term)
                ? _allItems
                : _allItems.Where(x =>
                    SearchTextHelper.Normalize(x.Pelatis)
                        .Contains(term)
                    ||
                    SearchTextHelper.Normalize(x.Tilefono)
                        .Contains(term)
                    ||
                    SearchTextHelper.Normalize(x.KodikosKaiXalia)
                        .Contains(term)
                    ||
                    SearchTextHelper.Normalize(x.Sxolio)
                        .Contains(term)
                    ||
                    SearchTextHelper.Normalize(x.SxolioOloklirosis)
                        .Contains(term));

        Items.Clear();

        foreach (var item in filtered)
        {
            Items.Add(item);
        }

        OnPropertyChanged(nameof(Count));
    }

    private void DeleteSelected()
    {
        var selectedIds = Items
            .Where(x => x.IsSelected)
            .Select(x => x.KatagrafiId)
            .ToList();

        if (selectedIds.Count == 0)
        {
            MessageBox.Show(
                "Επίλεξε τουλάχιστον μία εγγραφή.",
                "Ιστορικό",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        var result = MessageBox.Show(
            $"Να διαγραφούν οριστικά {selectedIds.Count} εγγραφές ιστορικού;",
            "Οριστική διαγραφή",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            _katagrafiService.DeleteHistory(selectedIds);
            LoadHistory();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η διαγραφή απέτυχε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}