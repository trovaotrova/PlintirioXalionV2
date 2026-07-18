using System.Windows;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Views;

public partial class ParaggeliaDetailsWindow : Window
{
    public ParaggeliaDetailsWindow(
        ParaggeliaDetailsViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }

    private void Close_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }
}