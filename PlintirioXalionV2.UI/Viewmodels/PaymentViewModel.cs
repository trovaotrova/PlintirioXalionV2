using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;

namespace PlintirioXalionV2.UI.ViewModels;

public class PaymentViewModel : BaseViewModel
{
    private readonly IParaggeliaService _paraggeliaService;
    private readonly PelatisParaggeliaItem _paraggelia;

    private decimal _poso;
    private string _troposPliromis = "Μετρητά";
    private string _paratiriseis = string.Empty;
    private DateTime _imerominiaPliromis = DateTime.Today;

    public string KodikosXalion =>
        _paraggelia.KodikosXalion;

    public decimal TrexonYpoloipo =>
        _paraggelia.Ypoloipo;

    public string[] TropoiPliromis { get; } =
    {
        "Μετρητά",
        "Κάρτα",
        "Τραπεζική κατάθεση",
        "Άλλο"
    };

    public decimal Poso
    {
        get => _poso;
        set => SetProperty(ref _poso, value);
    }

    public string TroposPliromis
    {
        get => _troposPliromis;
        set => SetProperty(ref _troposPliromis, value);
    }

    public string Paratiriseis
    {
        get => _paratiriseis;
        set => SetProperty(ref _paratiriseis, value);
    }

    public DateTime ImerominiaPliromis
    {
        get => _imerominiaPliromis;
        set => SetProperty(ref _imerominiaPliromis, value);
    }

    public ICommand SaveCommand { get; }

    public event Action<bool?>? RequestClose;

    public PaymentViewModel(
        IParaggeliaService paraggeliaService,
        PelatisParaggeliaItem paraggelia)
    {
        _paraggeliaService = paraggeliaService;
        _paraggelia = paraggelia;

        SaveCommand =
            new RelayCommand(_ => Save());
    }

    private void Save()
    {
        if (Poso <= 0)
        {
            MessageBox.Show(
                "Συμπλήρωσε ποσό μεγαλύτερο από μηδέν.",
                "Καταχώρηση πληρωμής",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        if (TrexonYpoloipo <= 0)
        {
            MessageBox.Show(
                "Η συγκεκριμένη παραγγελία δεν έχει υπόλοιπο.",
                "Καταχώρηση πληρωμής",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        if (Poso > TrexonYpoloipo)
        {
            var result = MessageBox.Show(
                $"Το ποσό είναι μεγαλύτερο από το υπόλοιπο.\n\n" +
                $"Υπόλοιπο: {TrexonYpoloipo:N2} €\n" +
                $"Πληρωμή: {Poso:N2} €\n\n" +
                "Θέλεις να συνεχίσεις;",
                "Μεγαλύτερη πληρωμή",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;
        }

        if (string.IsNullOrWhiteSpace(TroposPliromis))
        {
            MessageBox.Show(
                "Επίλεξε τρόπο πληρωμής.",
                "Καταχώρηση πληρωμής",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var pliromi = new Pliromi
        {
            ParaggeliaId =
                _paraggelia.ParaggeliaId,

            Poso = Poso,

            ImerominiaPliromis =
                ImerominiaPliromis.Date
                    .Add(DateTime.Now.TimeOfDay),

            TroposPliromis =
                TroposPliromis.Trim(),

            Paratiriseis =
                string.IsNullOrWhiteSpace(Paratiriseis)
                    ? null
                    : Paratiriseis.Trim()
        };

        try
        {
            _paraggeliaService.AddPayment(pliromi);

            RequestClose?.Invoke(true);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η πληρωμή δεν αποθηκεύτηκε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}