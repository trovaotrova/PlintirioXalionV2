using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.UI.ViewModels;

namespace PlintirioXalionV2.UI.Views;

public partial class DromologioView : UserControl
{
    private Point _dragStartPoint;

    private DromologioStasiListItem? _draggedStasi;

    public DromologioView()
    {
        InitializeComponent();
    }

    private void DromologioDataGrid_PreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        _dragStartPoint = e.GetPosition(null);

        var row = FindVisualParent<DataGridRow>(
            e.OriginalSource as DependencyObject);

        _draggedStasi =
            row?.Item as DromologioStasiListItem;
    }

    private void DromologioDataGrid_PreviewMouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
            return;

        if (_draggedStasi == null)
            return;

        Point currentPosition = e.GetPosition(null);

        Vector difference =
            _dragStartPoint - currentPosition;

        bool movedEnough =
            Math.Abs(difference.X) >
            SystemParameters.MinimumHorizontalDragDistance
            ||
            Math.Abs(difference.Y) >
            SystemParameters.MinimumVerticalDragDistance;

        if (!movedEnough)
            return;

        DragDrop.DoDragDrop(
            DromologioDataGrid,
            _draggedStasi,
            DragDropEffects.Move);
    }

    private void DromologioDataGrid_DragOver(
        object sender,
        DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(
                typeof(DromologioStasiListItem)))
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;

            return;
        }

        e.Effects = DragDropEffects.Move;
        e.Handled = true;
    }

    private void DromologioDataGrid_Drop(
        object sender,
        DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(
                typeof(DromologioStasiListItem)))
        {
            return;
        }

        var draggedStasi =
            e.Data.GetData(
                typeof(DromologioStasiListItem))
            as DromologioStasiListItem;

        var row = FindVisualParent<DataGridRow>(
            e.OriginalSource as DependencyObject);

        var targetStasi =
            row?.Item as DromologioStasiListItem;

        if (draggedStasi == null ||
            targetStasi == null)
        {
            return;
        }

        if (DataContext is not DromologioViewModel viewModel)
            return;

        viewModel.MoveStasi(
            draggedStasi,
            targetStasi);

        DromologioDataGrid.SelectedItem =
            draggedStasi;

        _draggedStasi = null;
    }

    private static T? FindVisualParent<T>(
        DependencyObject? child)
        where T : DependencyObject
    {
        while (child != null)
        {
            if (child is T parent)
                return parent;

            child = VisualTreeHelper.GetParent(child);
        }

        return null;
    }
}