using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Helpers;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;
using PlintirioXalionV2.UI.Views;

namespace PlintirioXalionV2.UI.ViewModels;

public class EkkremeisMetriseisViewModel : BaseViewModel
{
    private readonly IParaggeliaService _paraggeliaService;

    private readonly List<EkkremisMetrisiItem> _allItems = new();

    private string _searchText = string.Empty;
    private EkkremisMetrisiItem? _selectedItem;

    public ObservableCollection<EkkremisMetrisiItem> Items { get; }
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

    public EkkremisMetrisiItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (!SetProperty(ref _selectedItem, value))
                return;

            CommandManager.InvalidateRequerySuggested();
        }
    }

    public int ItemsCount => Items.Count;

    public ICommand RefreshCommand { get; }

    public ICommand CompleteMeasurementCommand { get; }

    public EkkremeisMetriseisViewModel(
        IParaggeliaService paraggeliaService)
    {
        _paraggeliaService = paraggeliaService;

        RefreshCommand =
            new RelayCommand(_ => LoadItems());

        CompleteMeasurementCommand =
            new RelayCommand(
                _ => OpenMeasurement(),
                _ => SelectedItem != null);

        LoadItems();
    }

    public void LoadItems()
    {
        try
        {
            _allItems.Clear();

            _allItems.AddRange(
                _paraggeliaService.GetPendingMeasurements());

            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση των εκκρεμών μετρήσεων.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ApplyFilter()
    {
        string term =
            SearchTextHelper.Normalize(SearchText);

        IEnumerable<EkkremisMetrisiItem> filtered =
            string.IsNullOrWhiteSpace(term)
                ? _allItems
                : _allItems.Where(x =>
                    SearchTextHelper
                        .Normalize(x.KodikosXalion)
                        .Contains(term)
                    ||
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
                        .Contains(term));

        Items.Clear();

        foreach (var item in filtered)
        {
            Items.Add(item);
        }

        OnPropertyChanged(nameof(ItemsCount));
    }

    private void OpenMeasurement()
    {
        if (SelectedItem == null)
            return;

        var viewModel =
            new CompleteMeasurementViewModel(
                _paraggeliaService,
                SelectedItem);

        var window =
            new CompleteMeasurementWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

        bool? result = window.ShowDialog();

        if (result == true)
        {
            SelectedItem = null;
            LoadItems();

            MessageBox.Show(
                "Η μέτρηση αποθηκεύτηκε επιτυχώς.",
                "Συμπλήρωση μέτρησης",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}