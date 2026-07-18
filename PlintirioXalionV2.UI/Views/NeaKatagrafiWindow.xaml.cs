using System.Windows;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Views;

public partial class NeaKatagrafiWindow : Window
{
    public NeaKatagrafiWindow(
        NeaKatagrafiViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;

        viewModel.RequestClose += result =>
        {
            DialogResult = result;
            Close();
        };
    }

    private void Cancel_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}