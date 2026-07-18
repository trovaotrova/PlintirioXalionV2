using System.Collections.ObjectModel;
using System.Windows;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Interfaces;

namespace PlintirioXalionV2.UI.ViewModels;

public class ParaggeliaDetailsViewModel : BaseViewModel
{
    private readonly IParaggeliaService _paraggeliaService;
    private readonly int _paraggeliaId;

    private ParaggeliaDetailsModel? _details;

    public ObservableCollection<ParaggeliaXaliDetailsItem> Xalia
    {
        get;
    } = new();

    public ParaggeliaDetailsModel? Details
    {
        get => _details;
        private set
        {
            if (!SetProperty(ref _details, value))
                return;

            OnPropertyChanged(nameof(KodikosXalion));
            OnPropertyChanged(nameof(Pelatis));
            OnPropertyChanged(nameof(Katastasi));
            OnPropertyChanged(nameof(Imerominia));
            OnPropertyChanged(nameof(SynolikaTetragonika));
            OnPropertyChanged(nameof(TelikoPoso));
            OnPropertyChanged(nameof(Pliromeno));
            OnPropertyChanged(nameof(Ypoloipo));
            OnPropertyChanged(nameof(Paratiriseis));
        }
    }

    public string KodikosXalion =>
        Details?.KodikosXalion ?? string.Empty;

    public string Pelatis =>
        Details?.Pelatis ?? string.Empty;

    public string Katastasi =>
        Details?.KatastasiProvoli ?? string.Empty;

    public string Imerominia =>
        Details?.ImerominiaParalavis
            .ToString("dd/MM/yyyy")
        ?? string.Empty;

    public decimal SynolikaTetragonika =>
        Details?.SynolikaTetragonika ?? 0;

    public decimal TelikoPoso =>
        Details?.TelikoPoso ?? 0;

    public decimal Pliromeno =>
        Details?.Pliromeno ?? 0;

    public decimal Ypoloipo =>
        Details?.Ypoloipo ?? 0;

    public string Paratiriseis =>
        Details?.Paratiriseis ?? string.Empty;

    public ParaggeliaDetailsViewModel(
        IParaggeliaService paraggeliaService,
        int paraggeliaId)
    {
        _paraggeliaService = paraggeliaService;
        _paraggeliaId = paraggeliaId;

        Load();
    }

    private void Load()
    {
        try
        {
            Details =
                _paraggeliaService.GetDetails(
                    _paraggeliaId);

            if (Details == null)
            {
                MessageBox.Show(
                    "Η παραγγελία δεν βρέθηκε.",
                    "Παραγγελία",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            Xalia.Clear();

            foreach (var xali in Details.Xalia)
            {
                Xalia.Add(xali);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση της παραγγελίας.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}