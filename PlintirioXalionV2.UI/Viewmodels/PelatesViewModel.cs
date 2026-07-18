using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Services.Helpers;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;
using Microsoft.Extensions.DependencyInjection;
using PlintirioXalionV2.UI.Views;

namespace PlintirioXalionV2.UI.ViewModels;

public class PelatesViewModel : BaseViewModel
{
    private readonly IParaggeliaService _paraggeliaService;
    private readonly IServiceProvider _serviceProvider;
    private readonly IPelatisService _pelatisService;

    private readonly List<Pelatis> _allPelates = new();

    private string _searchText = string.Empty;
    private Pelatis? _selectedPelatis;
    public ICommand AddCommand { get; }

    public ICommand EditCommand { get; }
    public ICommand NewReceiptCommand { get; }

    public ObservableCollection<Pelatis> Pelates { get; }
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

    public Pelatis? SelectedPelatis
    {
        get => _selectedPelatis;
        set
        {
            if (!SetProperty(ref _selectedPelatis, value))
                return;

            CommandManager.InvalidateRequerySuggested();
        }
    }

    public int PelatesCount => Pelates.Count;

    public ICommand RefreshCommand { get; }

    public ICommand DeactivateCommand { get; }

    public PelatesViewModel(
      IPelatisService pelatisService,
      IParaggeliaService paraggeliaService)
    {
        _pelatisService = pelatisService;
        _paraggeliaService = paraggeliaService;

        RefreshCommand =
            new RelayCommand(_ => LoadPelates());

        AddCommand =
            new RelayCommand(_ => OpenAddWindow());

        EditCommand =
            new RelayCommand(
                _ => OpenEditWindow(),
                _ => SelectedPelatis != null);

        NewReceiptCommand =
            new RelayCommand(
                _ => OpenNewReceiptWindow(),
                _ => SelectedPelatis != null);

        DeactivateCommand =
            new RelayCommand(
                _ => DeactivateSelectedPelatis(),
                _ => SelectedPelatis != null);

        LoadPelates();
    }

    private void OpenNewReceiptWindow()
    {
        if (SelectedPelatis == null)
            return;

        var freshPelatis = _pelatisService.GetById(
            SelectedPelatis.PelatisId);

        if (freshPelatis == null)
            return;

        var viewModel =
            new NeaParalaviXalionViewModel(
                _paraggeliaService,
                freshPelatis);

        var window =
            new NeaParalaviXalionWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

        bool? result = window.ShowDialog();

        if (result == true)
        {
            MessageBox.Show(
                "Η παραλαβή καταχωρήθηκε και βρίσκεται σε αναμονή μέτρησης.",
                "Παραλαβή χαλιών",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private void OpenAddWindow()
    {
        var viewModel = new PelatisEditViewModel(
            _pelatisService);

        var window = new PelatisEditWindow(viewModel);

        bool? result = window.ShowDialog();

        if (result == true)
            LoadPelates();
    }

    public void OpenSelectedCustomerDetails()
    {
        if (SelectedPelatis == null)
            return;

        var viewModel =
            new PelatisDetailsViewModel(
                _pelatisService,
                _paraggeliaService,
                SelectedPelatis.PelatisId);

        var window =
            new PelatisDetailsWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

        window.ShowDialog();

        LoadPelates();
    }

    private void OpenEditWindow()
    {
        if (SelectedPelatis == null)
            return;

        var freshPelatis = _pelatisService.GetById(
            SelectedPelatis.PelatisId);

        if (freshPelatis == null)
            return;

        var viewModel = new PelatisEditViewModel(
            _pelatisService,
            freshPelatis);

        var window = new PelatisEditWindow(viewModel);

        bool? result = window.ShowDialog();

        if (result == true)
            LoadPelates();
    }
    public void LoadPelates()
    {
        try
        {
            _allPelates.Clear();
            _allPelates.AddRange(
                _pelatisService.GetAllActive());

            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση των πελατών.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ApplyFilter()
    {
        string term =
            SearchTextHelper.Normalize(SearchText);

        IEnumerable<Pelatis> filtered =
            string.IsNullOrWhiteSpace(term)
                ? _allPelates
                : _allPelates.Where(p =>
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
                        .Contains(term));

        Pelates.Clear();

        foreach (var pelatis in filtered)
        {
            Pelates.Add(pelatis);
        }

        OnPropertyChanged(nameof(PelatesCount));
    }

    private void DeactivateSelectedPelatis()
    {
        if (SelectedPelatis == null)
            return;

        var result = MessageBox.Show(
            $"Να αφαιρεθεί ο πελάτης \"{SelectedPelatis.Onomateponymo}\" από τους ενεργούς πελάτες;",
            "Αφαίρεση πελάτη",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            _pelatisService.Deactivate(
                SelectedPelatis.PelatisId);

            SelectedPelatis = null;

            LoadPelates();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η ενέργεια απέτυχε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}