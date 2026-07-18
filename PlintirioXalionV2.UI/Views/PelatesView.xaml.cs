using System.Windows.Controls;
using System.Windows.Input;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Views;

public partial class PelatesView : UserControl
{
    public PelatesView()
    {
        InitializeComponent();
    }

    private void PelatesDataGrid_MouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (DataContext is not PelatesViewModel viewModel)
            return;

        viewModel.OpenSelectedCustomerDetails();
    }
}