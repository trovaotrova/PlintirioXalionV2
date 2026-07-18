using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;

namespace PlintirioXalionV2.UI.ViewModels;

public class NeaParalaviXalionViewModel : BaseViewModel
{
    private readonly IParaggeliaService _paraggeliaService;
    private readonly Pelatis _pelatis;

    private string _kodikosXalion = string.Empty;
    private int _dilomenaTemaxia = 1;
    private bool _proorizetaiGiaFylaxi;
    private DateTime _imerominiaParalavis = DateTime.Today;
    private string _paratiriseis = string.Empty;

    public string PelatisTitle =>
        _pelatis.Onomateponymo;

    public string PelatisDetails
    {
        get
        {
            string area = string.Join(
                " — ",
                new[]
                {
                    _pelatis.Perioxi,
                    _pelatis.Diefthinsi
                }
                .Where(x => !string.IsNullOrWhiteSpace(x)));

            return string.IsNullOrWhiteSpace(area)
                ? _pelatis.Tilefono1
                : $"{_pelatis.Tilefono1} — {area}";
        }
    }

    public string KodikosXalion
    {
        get => _kodikosXalion;
        set => SetProperty(ref _kodikosXalion, value);
    }

    public int DilomenaTemaxia
    {
        get => _dilomenaTemaxia;
        set => SetProperty(ref _dilomenaTemaxia, value);
    }

    public bool ProorizetaiGiaFylaxi
    {
        get => _proorizetaiGiaFylaxi;
        set => SetProperty(ref _proorizetaiGiaFylaxi, value);
    }

    public DateTime ImerominiaParalavis
    {
        get => _imerominiaParalavis;
        set => SetProperty(ref _imerominiaParalavis, value);
    }

    public string Paratiriseis
    {
        get => _paratiriseis;
        set => SetProperty(ref _paratiriseis, value);
    }

    public ICommand SelectPlisimoCommand { get; }

    public ICommand SelectFylaxiCommand { get; }

    public ICommand SaveCommand { get; }

    public event Action<bool?>? RequestClose;

    public NeaParalaviXalionViewModel(
        IParaggeliaService paraggeliaService,
        Pelatis pelatis)
    {
        _paraggeliaService = paraggeliaService;
        _pelatis = pelatis;

        SelectPlisimoCommand =
            new RelayCommand(
                _ => ProorizetaiGiaFylaxi = false);

        SelectFylaxiCommand =
            new RelayCommand(
                _ => ProorizetaiGiaFylaxi = true);

        SaveCommand =
            new RelayCommand(_ => Save());
    }

    private void Save()
    {
        string kodikos = KodikosXalion.Trim();

        if (string.IsNullOrWhiteSpace(kodikos))
        {
            MessageBox.Show(
                "Συμπλήρωσε τον κωδικό χαλιών.",
                "Νέα παραλαβή",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        if (!kodikos.All(char.IsDigit))
        {
            MessageBox.Show(
                "Ο κωδικός πρέπει να περιέχει μόνο ψηφία.",
                "Νέα παραλαβή",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        int expectedLength =
            _pelatis.KatigoriaPerioxis == "Πόλη"
                ? 4
                : 3;

        if (kodikos.Length != expectedLength)
        {
            MessageBox.Show(
                _pelatis.KatigoriaPerioxis == "Πόλη"
                    ? "Για πελάτη πόλης ο κωδικός πρέπει να είναι 4ψήφιος."
                    : "Για πελάτη χωριού ο κωδικός πρέπει να είναι 3ψήφιος.",
                "Νέα παραλαβή",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        if (DilomenaTemaxia <= 0)
        {
            MessageBox.Show(
                "Τα τεμάχια πρέπει να είναι τουλάχιστον 1.",
                "Νέα παραλαβή",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var paraggelia = new Paraggelia
        {
            PelatisId = _pelatis.PelatisId,
            KodikosXalion = kodikos,
            ImerominiaParalavis =
                DateOnly.FromDateTime(ImerominiaParalavis),
            DilomenaTemaxia = DilomenaTemaxia,
            ProorizetaiGiaFylaxi =
                ProorizetaiGiaFylaxi,
            Ekptosi = 0,
            Paratiriseis =
                string.IsNullOrWhiteSpace(Paratiriseis)
                    ? null
                    : Paratiriseis.Trim(),
            CreatedAt = DateTime.Now
        };

        try
        {
            _paraggeliaService.AddInitialReceipt(
                paraggelia);

            RequestClose?.Invoke(true);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η παραλαβή δεν αποθηκεύτηκε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}