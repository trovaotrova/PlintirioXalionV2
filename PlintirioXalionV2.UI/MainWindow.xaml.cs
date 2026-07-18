using System.Windows;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }
}