using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Views;

public partial class PelatisHistoryWindow : Window
{
    public PelatisHistoryWindow(
        PelatisHistoryViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }

    private void ParaggeliesDataGrid_MouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (DataContext is not
            PelatisHistoryViewModel viewModel)
        {
            return;
        }

        if (viewModel
            .OrderDetailsCommand
            .CanExecute(null))
        {
            viewModel
                .OrderDetailsCommand
                .Execute(null);
        }
    }

    private void Close_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }
}