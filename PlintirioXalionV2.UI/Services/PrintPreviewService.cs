using System.Windows;
using System.Windows.Documents;
using PlintirioXalionV2.UI.Views;

namespace PlintirioXalionV2.UI.Services;

public class PrintPreviewService : IPrintPreviewService
{
    public void Show(
        FlowDocument document,
        string printJobName)
    {
        var window = new PrintPreviewWindow(
            document,
            printJobName);

        if (Application.Current.MainWindow != null)
        {
            window.Owner =
                Application.Current.MainWindow;
        }

        window.ShowDialog();
    }
}