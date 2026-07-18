using System.Windows.Input;
using PlintirioXalionV2.UI.Commands;
using PlintirioXalionV2.UI.Services;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using PlintirioXalionV2.UI.Views;

namespace PlintirioXalionV2.UI.ViewModels;

public class MainViewModel : BaseViewModel
{
    public ICommand IstorikoCommand { get; }
    public ICommand DromologioCommand { get; }
    public ICommand KatagrafesCommand { get; }
    private readonly IServiceProvider _serviceProvider;
    private readonly INavigationService _navigationService;
    public BaseViewModel? CurrentViewModel =>
        _navigationService.CurrentViewModel;
    public ICommand NeaKatagrafiCommand { get; }
    public ICommand PelatesCommand { get; }
    public ICommand EkkremeisMetriseisCommand { get; }
    public ICommand DashboardCommand { get; }
    public MainViewModel(
    INavigationService navigationService,
    IServiceProvider serviceProvider)
    {
        DromologioCommand = new RelayCommand(
    _ => _navigationService
        .NavigateTo<DromologioViewModel>());
        _navigationService = navigationService;
        _serviceProvider = serviceProvider;
        _navigationService.CurrentViewModelChanged +=
            OnCurrentViewModelChanged;
        KatagrafesCommand = new RelayCommand(
    _ => _navigationService
        .NavigateTo<KatagrafesViewModel>());
        PelatesCommand = new RelayCommand(
            _ => _navigationService
                .NavigateTo<PelatesViewModel>());
        NeaKatagrafiCommand = new RelayCommand(
            _ => OpenNeaKatagrafi());
        _navigationService.NavigateTo<PelatesViewModel>();
        IstorikoCommand = new RelayCommand(
    _ => _navigationService
        .NavigateTo<IstorikoViewModel>());
        EkkremeisMetriseisCommand = new RelayCommand(
    _ => _navigationService
        .NavigateTo<EkkremeisMetriseisViewModel>());
        DashboardCommand = new RelayCommand(
    _ => _navigationService
        .NavigateTo<DashboardViewModel>());
    }
    private void OpenNeaKatagrafi()
    {
        var window = _serviceProvider
            .GetRequiredService<NeaKatagrafiWindow>();

        if (Application.Current.MainWindow != null)
        {
            window.Owner = Application.Current.MainWindow;
        }

        bool? result = window.ShowDialog();

        if (result == true)
        {
            _navigationService
                .NavigateTo<KatagrafesViewModel>();
        }
    }
    private void OnCurrentViewModelChanged()
    {
        OnPropertyChanged(nameof(CurrentViewModel));
    }
}