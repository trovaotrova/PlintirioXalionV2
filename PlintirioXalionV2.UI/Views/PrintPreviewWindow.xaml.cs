using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace PlintirioXalionV2.UI.Views;

public partial class PrintPreviewWindow : Window
{
    private readonly FlowDocument _document;
    private readonly string _printJobName;

    public PrintPreviewWindow(
        FlowDocument document,
        string printJobName)
    {
        InitializeComponent();

        _document = document;
        _printJobName = printJobName;

        DocumentViewer.Document = _document;
    }

    private void Print_Click(
        object sender,
        RoutedEventArgs e)
    {
        var printDialog = new PrintDialog();

        // Προτείνουμε Α4 landscape στον εκτυπωτή.
        printDialog.PrintTicket.PageOrientation =
            PageOrientation.Landscape;

        printDialog.PrintTicket.PageMediaSize =
            new PageMediaSize(PageMediaSizeName.ISOA4);

        if (printDialog.ShowDialog() != true)
            return;

        _document.PageWidth =
            printDialog.PrintableAreaWidth;

        _document.PageHeight =
            printDialog.PrintableAreaHeight;

        _document.PagePadding =
            new Thickness(25);

        _document.ColumnWidth =
            double.PositiveInfinity;

        var paginator =
            ((IDocumentPaginatorSource)_document)
            .DocumentPaginator;

        printDialog.PrintDocument(
            paginator,
            _printJobName);
    }

    private void Close_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }
}