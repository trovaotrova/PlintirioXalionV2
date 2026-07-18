using System.Windows.Controls;
using System.Windows.Input;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
    }

    private void OfeilesDataGrid_MouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (DataContext is not DashboardViewModel viewModel)
            return;

        viewModel.OpenSelectedCustomer();
    }
}