using Microsoft.Extensions.DependencyInjection;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public BaseViewModel? CurrentViewModel { get; private set; }

    public event Action? CurrentViewModelChanged;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>()
        where TViewModel : BaseViewModel
    {
        CurrentViewModel =
            _serviceProvider.GetRequiredService<TViewModel>();

        CurrentViewModelChanged?.Invoke();
    }
}