using System.Windows;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Views;

public partial class PelatisEditWindow : Window
{
    public PelatisEditWindow(PelatisEditViewModel viewModel)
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