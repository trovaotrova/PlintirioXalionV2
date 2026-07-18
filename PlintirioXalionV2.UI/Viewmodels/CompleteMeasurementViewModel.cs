using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;
using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.UI.ViewModels;

public class CompleteMeasurementViewModel : BaseViewModel
{
    private readonly IParaggeliaService _paraggeliaService;
    private readonly EkkremisMetrisiItem _item;

    public ObservableCollection<MetrisiXaliGrammiViewModel> Xalia
    {
        get;
    } = new();
    public IReadOnlyList<TyposTemaxiou> TypoiTemaxion { get; }
    = Enum.GetValues<TyposTemaxiou>();
    public string KodikosXalion =>
        _item.KodikosXalion;

    public string Pelatis =>
        _item.Pelatis;

    public string ProvoliTemaxion =>
        _item.ProvoliTemaxion;

    public bool EinaiFylaxi =>
        _item.ProorizetaiGiaFylaxi;

    public decimal SynolikaTetragonika =>
        Xalia.Sum(x => x.Tetragonika);

    public decimal SynolikoPoso =>
        Xalia.Sum(x => x.SynolikoPoso);

    public ICommand SaveCommand { get; }

    public event Action<bool?>? RequestClose;

    public CompleteMeasurementViewModel(
        IParaggeliaService paraggeliaService,
        EkkremisMetrisiItem item)
    {
        var savedMeasurements =
    _paraggeliaService.GetSavedMeasurements(
        item.ParaggeliaId);

        for (int i = 0; i < item.DilomenaTemaxia; i++)
        {
            var saved = i < savedMeasurements.Count
                ? savedMeasurements[i]
                : null;

            var grammi = new MetrisiXaliGrammiViewModel
            {
                Arithmos = i + 1,
                TyposTemaxiou =
    saved?.TyposTemaxiou
    ?? TyposTemaxiou.Xali,
                XaliId = saved?.XaliId,
                Perigrafi = saved?.Perigrafi ?? string.Empty,
                Platos = saved?.Platos ?? 0,
                Mikos = saved?.Mikos ?? 0,
                TimiAnaTm = saved?.TimiAnaTm ?? 0,
                TimiFylaxisAnaTm =
                    saved?.TimiFylaxisAnaTm ?? 0,
                Paratiriseis =
                    saved?.Paratiriseis ?? string.Empty
            };

            grammi.PropertyChanged += Grammi_PropertyChanged;

            Xalia.Add(grammi);
        }
        SaveCommand =
            new RelayCommand(_ => Save());
    }

    private void Grammi_PropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName is
            nameof(MetrisiXaliGrammiViewModel.Platos)
            or nameof(MetrisiXaliGrammiViewModel.Mikos)
            or nameof(MetrisiXaliGrammiViewModel.TimiAnaTm)
            or nameof(MetrisiXaliGrammiViewModel.TimiFylaxisAnaTm))
        {
            OnPropertyChanged(nameof(SynolikaTetragonika));
            OnPropertyChanged(nameof(SynolikoPoso));
        }
    }

    private void Save()
    {
        foreach (var grammi in Xalia)
        {
            bool completelyEmpty =
                grammi.Platos == 0 &&
                grammi.Mikos == 0 &&
                grammi.TimiAnaTm == 0;

            if (completelyEmpty)
                continue;

            bool partiallyFilled =
                grammi.Platos <= 0 ||
                grammi.Mikos <= 0;

            if (partiallyFilled)
            {
                MessageBox.Show(
                    $"Το χαλί #{grammi.Arithmos} έχει μερικώς συμπληρωμένα στοιχεία.\n\n" +
                    "Συμπλήρωσε πλάτος και μήκος ή άφησε ολόκληρη τη γραμμή κενή.",
                    "Έλεγχος μέτρησης",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (grammi.TimiAnaTm < 0)
            {
                MessageBox.Show(
                    $"Η τιμή στο χαλί #{grammi.Arithmos} δεν είναι σωστή.",
                    "Έλεγχος μέτρησης",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }
        

        if (grammi.TimiAnaTm < 0)
            {
                MessageBox.Show(
                    $"Η τιμή πλύσης στο χαλί " +
                    $"#{grammi.Arithmos} δεν είναι σωστή.",
                    "Έλεγχος μέτρησης",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (EinaiFylaxi &&
                grammi.TimiFylaxisAnaTm < 0)
            {
                MessageBox.Show(
                    $"Η τιμή φύλαξης στο χαλί " +
                    $"#{grammi.Arithmos} δεν είναι σωστή.",
                    "Έλεγχος μέτρησης",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }
        }

        var inputs = Xalia
    .Where(x =>
        x.Platos > 0 &&
        x.Mikos > 0)
    .Select(x => new XaliMeasurementInput
    {
        XaliId = x.XaliId,
        TyposTemaxiou = x.TyposTemaxiou,
        Platos = x.Platos,
        Mikos = x.Mikos,
        TimiAnaTm = x.TimiAnaTm,

        TimiFylaxisAnaTm =
            EinaiFylaxi
                ? x.TimiFylaxisAnaTm
                : 0,

        Perigrafi =
            CleanOptional(x.Perigrafi),

        Paratiriseis =
            CleanOptional(x.Paratiriseis)
    })
    .ToList();

        try
        {
            _paraggeliaService.CompleteMeasurement(
                _item.ParaggeliaId,
                inputs);

            RequestClose?.Invoke(true);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η μέτρηση δεν αποθηκεύτηκε.\n\n{ex.Message}",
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