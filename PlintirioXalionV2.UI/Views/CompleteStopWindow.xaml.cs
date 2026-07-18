using System.Globalization;
using System.Windows;

namespace PlintirioXalionV2.UI.Views;

public partial class CompleteStopWindow : Window
{
    public decimal? PosoPouEispraktike { get; private set; }

    public string? SxolioOloklirosis { get; private set; }

    public CompleteStopWindow()
    {
        InitializeComponent();
    }

    private void Complete_Click(
        object sender,
        RoutedEventArgs e)
    {
        string posoText = PosoTextBox.Text.Trim();

        if (!string.IsNullOrWhiteSpace(posoText))
        {
            bool valid =
                decimal.TryParse(
                    posoText,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal poso)
                ||
                decimal.TryParse(
                    posoText.Replace(',', '.'),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out poso);

            if (!valid || poso < 0)
            {
                MessageBox.Show(
                    "Γράψε σωστό ποσό ή άφησέ το κενό.",
                    "Ολοκλήρωση",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            PosoPouEispraktike = poso;
        }

        SxolioOloklirosis =
            string.IsNullOrWhiteSpace(SxolioTextBox.Text)
                ? null
                : SxolioTextBox.Text.Trim();

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}