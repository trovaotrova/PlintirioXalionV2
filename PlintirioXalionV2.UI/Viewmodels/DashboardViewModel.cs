using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;
using PlintirioXalionV2.UI.Services;
using PlintirioXalionV2.UI.Views;

namespace PlintirioXalionV2.UI.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly IDashboardService _dashboardService;
    private readonly IPelatisService _pelatisService;
    private readonly IParaggeliaService _paraggeliaService;
    private readonly INavigationService _navigationService;

    private int _ekkremeisKatagrafes;
    private int _simerinesStaseis;
    private int _ekkremeisMetriseis;
    private decimal _synolikesOfeiles;

    private DashboardOfiliItem? _selectedOfili;
    private DashboardDromologioItem? _selectedDromologio;

    public ObservableCollection<DashboardOfiliItem> Ofeiles { get; }
        = new();

    public ObservableCollection<DashboardDromologioItem>
        EpomenaDromologia
    { get; } = new();

    public int EkkremeisKatagrafes
    {
        get => _ekkremeisKatagrafes;
        private set => SetProperty(
            ref _ekkremeisKatagrafes,
            value);
    }

    public int SimerinesStaseis
    {
        get => _simerinesStaseis;
        private set => SetProperty(
            ref _simerinesStaseis,
            value);
    }

    public int EkkremeisMetriseis
    {
        get => _ekkremeisMetriseis;
        private set => SetProperty(
            ref _ekkremeisMetriseis,
            value);
    }

    public decimal SynolikesOfeiles
    {
        get => _synolikesOfeiles;
        private set => SetProperty(
            ref _synolikesOfeiles,
            value);
    }

    public DashboardOfiliItem? SelectedOfili
    {
        get => _selectedOfili;
        set
        {
            if (!SetProperty(
                    ref _selectedOfili,
                    value))
            {
                return;
            }

            CommandManager.InvalidateRequerySuggested();
        }
    }

    public DashboardDromologioItem? SelectedDromologio
    {
        get => _selectedDromologio;
        set
        {
            if (!SetProperty(
                    ref _selectedDromologio,
                    value))
            {
                return;
            }

            CommandManager.InvalidateRequerySuggested();
        }
    }

    public ICommand RefreshCommand { get; }

    public ICommand OpenCustomerCommand { get; }

    public ICommand OpenRouteCommand { get; }

    public ICommand OpenKatagrafesCommand { get; }

    public ICommand OpenMeasurementsCommand { get; }

    public ICommand OpenTodayRouteCommand { get; }

    public DashboardViewModel(
        IDashboardService dashboardService,
        IPelatisService pelatisService,
        IParaggeliaService paraggeliaService,
        INavigationService navigationService)
    {
        _dashboardService = dashboardService;
        _pelatisService = pelatisService;
        _paraggeliaService = paraggeliaService;
        _navigationService = navigationService;

        RefreshCommand =
            new RelayCommand(_ => Load());

        OpenCustomerCommand =
            new RelayCommand(
                _ => OpenSelectedCustomer(),
                _ => SelectedOfili != null);

        OpenRouteCommand =
            new RelayCommand(
                _ => OpenSelectedRoute(),
                _ => SelectedDromologio != null);

        OpenKatagrafesCommand =
            new RelayCommand(
                _ => _navigationService
                    .NavigateTo<KatagrafesViewModel>());

        OpenMeasurementsCommand =
            new RelayCommand(
                _ => _navigationService
                    .NavigateTo<EkkremeisMetriseisViewModel>());

        OpenTodayRouteCommand =
            new RelayCommand(
                _ => _navigationService
                    .NavigateTo<DromologioViewModel>());

        Load();
    }

    public void Load()
    {
        try
        {
            DashboardModel dashboard =
                _dashboardService.GetDashboard();

            EkkremeisKatagrafes =
                dashboard.EkkremeisKatagrafes;

            SimerinesStaseis =
                dashboard.SimerinesStaseis;

            EkkremeisMetriseis =
                dashboard.EkkremeisMetriseis;

            SynolikesOfeiles =
                dashboard.SynolikesOfeiles;

            Ofeiles.Clear();

            foreach (var item in dashboard.Ofeiles)
            {
                Ofeiles.Add(item);
            }

            EpomenaDromologia.Clear();

            foreach (var item in dashboard.EpomenaDromologia)
            {
                EpomenaDromologia.Add(item);
            }

            SelectedOfili = null;
            SelectedDromologio = null;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση της αρχικής οθόνης.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    public void OpenSelectedCustomer()
    {
        if (SelectedOfili == null)
            return;

        var viewModel =
            new PelatisDetailsViewModel(
                _pelatisService,
                _paraggeliaService,
                SelectedOfili.PelatisId);

        var window =
            new PelatisDetailsWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

        window.ShowDialog();

        Load();
    }

    public void OpenSelectedRoute()
    {
        if (SelectedDromologio == null)
            return;

        _navigationService
            .NavigateTo<DromologioViewModel>();
    }
}