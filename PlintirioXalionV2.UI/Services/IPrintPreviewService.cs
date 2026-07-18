using System.Windows.Documents;

namespace PlintirioXalionV2.UI.Services;

public interface IPrintPreviewService
{
    void Show(
        FlowDocument document,
        string printJobName);
}