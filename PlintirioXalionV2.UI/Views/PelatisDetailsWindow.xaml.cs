using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Views;

public partial class PelatisDetailsWindow : Window
{
    public PelatisDetailsWindow(
        PelatisDetailsViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }

    private void ParaggeliesDataGrid_MouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (DataContext is not PelatisDetailsViewModel viewModel)
            return;

        if (viewModel.OrderDetailsCommand.CanExecute(null))
        {
            viewModel.OrderDetailsCommand.Execute(null);
        }
    }
}