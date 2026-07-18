using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Services;

public interface INavigationService
{
    BaseViewModel? CurrentViewModel { get; }

    event Action? CurrentViewModelChanged;

    void NavigateTo<TViewModel>()
        where TViewModel : BaseViewModel;
}