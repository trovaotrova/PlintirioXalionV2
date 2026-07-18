using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;

namespace PlintirioXalionV2.UI.ViewModels;

public class PelatisEditViewModel : BaseViewModel
{
    private readonly IPelatisService _pelatisService;
    private readonly int? _pelatisId;

    private string _onomateponymo = string.Empty;
    private string _tilefono1 = string.Empty;
    private string? _tilefono2;
    private string? _perioxi;
    private string? _diefthinsi;
    private string _katigoriaPerioxis = "Χωριό";
    private string? _paratiriseis;

    public string Onomateponymo
    {
        get => _onomateponymo;
        set => SetProperty(ref _onomateponymo, value);
    }

    public string Tilefono1
    {
        get => _tilefono1;
        set => SetProperty(ref _tilefono1, value);
    }

    public string? Tilefono2
    {
        get => _tilefono2;
        set => SetProperty(ref _tilefono2, value);
    }

    public string? Perioxi
    {
        get => _perioxi;
        set => SetProperty(ref _perioxi, value);
    }

    public string? Diefthinsi
    {
        get => _diefthinsi;
        set => SetProperty(ref _diefthinsi, value);
    }

    public string KatigoriaPerioxis
    {
        get => _katigoriaPerioxis;
        set => SetProperty(ref _katigoriaPerioxis, value);
    }

    public string? Paratiriseis
    {
        get => _paratiriseis;
        set => SetProperty(ref _paratiriseis, value);
    }

    public string[] KatigoriesPerioxis { get; } =
    {
        "Πόλη",
        "Χωριό"
    };

    public bool IsEditMode => _pelatisId.HasValue;

    public string WindowTitle =>
        IsEditMode ? "Επεξεργασία Πελάτη" : "Νέος Πελάτης";

    public ICommand SaveCommand { get; }

    public event Action<bool?>? RequestClose;

    public PelatisEditViewModel(
        IPelatisService pelatisService,
        Pelatis? pelatis = null)
    {
        _pelatisService = pelatisService;

        if (pelatis != null)
        {
            _pelatisId = pelatis.PelatisId;

            Onomateponymo = pelatis.Onomateponymo;
            Tilefono1 = pelatis.Tilefono1;
            Tilefono2 = pelatis.Tilefono2;
            Perioxi = pelatis.Perioxi;
            Diefthinsi = pelatis.Diefthinsi;
            KatigoriaPerioxis = pelatis.KatigoriaPerioxis;
            Paratiriseis = pelatis.Paratiriseis;
        }

        SaveCommand = new RelayCommand(_ => Save());
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Onomateponymo))
        {
            MessageBox.Show(
                "Συμπλήρωσε ονοματεπώνυμο.",
                "Έλεγχος πελάτη",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        if (string.IsNullOrWhiteSpace(Tilefono1))
        {
            MessageBox.Show(
                "Συμπλήρωσε βασικό τηλέφωνο.",
                "Έλεγχος πελάτη",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var pelatis = new Pelatis
        {
            PelatisId = _pelatisId ?? 0,
            Onomateponymo = Onomateponymo.Trim(),
            Tilefono1 = Tilefono1.Trim(),
            Tilefono2 = CleanOptional(Tilefono2),
            Perioxi = CleanOptional(Perioxi),
            Diefthinsi = CleanOptional(Diefthinsi),
            KatigoriaPerioxis = KatigoriaPerioxis,
            Paratiriseis = CleanOptional(Paratiriseis),
            Energos = true,
            CreatedAt = DateTime.Now
        };

        try
        {
            if (IsEditMode)
                _pelatisService.Update(pelatis);
            else
                _pelatisService.Add(pelatis);

            RequestClose?.Invoke(true);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η αποθήκευση απέτυχε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private static string? CleanOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}