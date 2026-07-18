using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using PlintirioXalionV2.Core.Models;

namespace PlintirioXalionV2.UI.Printing;

public class DromologioPrintService
{
    public FlowDocument BuildDocument(
        DateOnly imerominia,
        IEnumerable<DromologioStasiListItem> staseis)
    {
        var document = new FlowDocument
        {
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = 10,

            // A4 landscape περίπου σε WPF device-independent pixels.
            PageWidth = 1122,
            PageHeight = 793,

            PagePadding = new Thickness(28),
            ColumnWidth = double.PositiveInfinity
        };

        AddHeader(document, imerominia);
        AddStopsTable(document, staseis);

        return document;
    }

    private static void AddHeader(
        FlowDocument document,
        DateOnly imerominia)
    {
        var title = new Paragraph
        {
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 4)
        };

        title.Inlines.Add(
            new Run("ΠΛΥΝΤΗΡΙΟ ΧΑΛΙΩΝ")
            {
                FontSize = 18,
                FontWeight = FontWeights.Bold
            });

        document.Blocks.Add(title);

        var subtitle = new Paragraph
        {
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 0, 0, 12)
        };

        subtitle.Inlines.Add(
            new Run($"ΔΡΟΜΟΛΟΓΙΟ {imerominia:dd/MM/yyyy}")
            {
                FontSize = 14,
                FontWeight = FontWeights.SemiBold
            });

        document.Blocks.Add(subtitle);
    }

    private static void AddStopsTable(
        FlowDocument document,
        IEnumerable<DromologioStasiListItem> staseis)
    {
        var table = new Table
        {
            CellSpacing = 0
        };

        table.Columns.Add(
            new TableColumn
            {
                Width = new GridLength(115)
            });

        table.Columns.Add(
            new TableColumn
            {
                Width = new GridLength(55)
            });

        table.Columns.Add(
            new TableColumn
            {
                Width = new GridLength(155)
            });

        table.Columns.Add(
            new TableColumn
            {
                Width = new GridLength(190)
            });

        table.Columns.Add(
            new TableColumn
            {
                Width = new GridLength(100)
            });

        table.Columns.Add(
            new TableColumn
            {
                Width = new GridLength(190)
            });

        table.Columns.Add(
            new TableColumn
            {
                Width = new GridLength(185)
            });

        var rowGroup = new TableRowGroup();
        table.RowGroups.Add(rowGroup);

        rowGroup.Rows.Add(CreateHeaderRow());

        foreach (var stasi in staseis.OrderBy(x => x.Seira))
        {
            rowGroup.Rows.Add(CreateStopRow(stasi));
        }

        document.Blocks.Add(table);
    }

    private static TableRow CreateHeaderRow()
    {
        var row = new TableRow
        {
            Background = Brushes.Gainsboro,
            FontWeight = FontWeights.Bold
        };

        row.Cells.Add(CreateCell("ΚΩΔΙΚΟΣ / ΧΑΛΙΑ", true));
        row.Cells.Add(CreateCell("ΩΡΑ", true));
        row.Cells.Add(CreateCell("ΠΕΛΑΤΗΣ", true));
        row.Cells.Add(CreateCell("ΔΙΕΥΘΥΝΣΗ / ΠΕΡΙΟΧΗ", true));
        row.Cells.Add(CreateCell("ΤΗΛΕΦΩΝΟ", true));
        row.Cells.Add(CreateCell("ΣΧΟΛΙΟ", true));
        row.Cells.Add(
            CreateCell(
                "ΝΕΑ ΠΑΡΑΛΑΒΗ / ΝΕΟΣ ΚΩΔΙΚΟΣ",
                true));

        return row;
    }

    private static TableRow CreateStopRow(
        DromologioStasiListItem stasi)
    {
        var row = new TableRow();

        string address = string.Join(
            " - ",
            new[]
            {
                stasi.Diefthinsi,
                stasi.Perioxi
            }
            .Where(x => !string.IsNullOrWhiteSpace(x)));

        row.Cells.Add(
            CreateCell(
                stasi.KodikosKaiXalia,
                bold: true,
                fontSize: 12));

        row.Cells.Add(
            CreateCell(
                stasi.Ora?.ToString("HH:mm") ?? string.Empty,
                bold: true));

        row.Cells.Add(
            CreateCell(stasi.Pelatis));

        row.Cells.Add(
            CreateCell(address));

        row.Cells.Add(
            CreateCell(stasi.Tilefono));

        row.Cells.Add(
            CreateCell(stasi.Sxolio));

        // Ένα ενιαίο κενό κελί ώστε ο οδηγός να γράψει, π.χ.:
        // Π4 Φ2 - 912 ή Π6 - 8088.
        row.Cells.Add(
            CreateCell("\n\n"));

        return row;
    }

    private static TableCell CreateCell(
        string? text,
        bool bold = false,
        double fontSize = 10)
    {
        var paragraph = new Paragraph
        {
            Margin = new Thickness(0),
            Padding = new Thickness(0),
            TextAlignment = TextAlignment.Left
        };

        paragraph.Inlines.Add(
            new Run(text ?? string.Empty)
            {
                FontWeight = bold
                    ? FontWeights.Bold
                    : FontWeights.Normal,

                FontSize = fontSize
            });

        return new TableCell(paragraph)
        {
            Padding = new Thickness(4, 3, 4, 3),
            BorderBrush = Brushes.Gray,
            BorderThickness = new Thickness(0.5)
        };
    }
}