using System.Windows;
using PlintirioXalionV2.UI.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
namespace PlintirioXalionV2.UI.Views;

public partial class CompleteMeasurementWindow : Window
{
    public CompleteMeasurementWindow(
        CompleteMeasurementViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;

        viewModel.RequestClose += result =>
        {
            DialogResult = result;
            Close();
        };
    }
    private void MeasurementsDataGrid_PreviewKeyDown(
    object sender,
    KeyEventArgs e)
    {
        if (e.Key is not (
            Key.Left or
            Key.Right or
            Key.Up or
            Key.Down or
            Key.Enter))
        {
            return;
        }

        if (MeasurementsDataGrid.CurrentCell.Column == null)
            return;

        MeasurementsDataGrid.CommitEdit(
            DataGridEditingUnit.Cell,
            true);

        int rowIndex =
            MeasurementsDataGrid.Items.IndexOf(
                MeasurementsDataGrid.CurrentItem);

        int columnIndex =
            MeasurementsDataGrid.Columns.IndexOf(
                MeasurementsDataGrid.CurrentCell.Column);

        int newRow = rowIndex;
        int newColumn = columnIndex;

        switch (e.Key)
        {
            case Key.Left:
                newColumn--;
                break;

            case Key.Right:
                newColumn++;
                break;

            case Key.Up:
                newRow--;
                break;

            case Key.Down:
            case Key.Enter:
                newRow++;
                break;
        }

        newRow = Math.Clamp(
            newRow,
            0,
            MeasurementsDataGrid.Items.Count - 1);

        newColumn = Math.Clamp(
            newColumn,
            0,
            MeasurementsDataGrid.Columns.Count - 1);

        var item =
            MeasurementsDataGrid.Items[newRow];

        var column =
            MeasurementsDataGrid.Columns[newColumn];

        MeasurementsDataGrid.CurrentCell =
            new DataGridCellInfo(item, column);

        MeasurementsDataGrid.SelectedCells.Clear();

        MeasurementsDataGrid.SelectedCells.Add(
            new DataGridCellInfo(item, column));

        MeasurementsDataGrid.ScrollIntoView(
            item,
            column);

        MeasurementsDataGrid.Dispatcher.BeginInvoke(
            DispatcherPriority.Input,
            new Action(() =>
            {
                MeasurementsDataGrid.BeginEdit();
            }));

        e.Handled = true;
    }
    private void Cancel_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
