using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;
using PlintirioXalionV2.UI.Printing;
using PlintirioXalionV2.UI.Services;
using PlintirioXalionV2.UI.Views;

namespace PlintirioXalionV2.UI.ViewModels;

public class DromologioViewModel : BaseViewModel
{
    private readonly IDromologioService _dromologioService;
    private readonly DromologioPrintService _printService;
    private readonly IPrintPreviewService _printPreviewService;

    private DateTime? _selectedDate = DateTime.Today;
    private string _oraEnarxisText = "08:00";
    private int _diastimaLepton = 15;
    private DromologioStasiListItem? _selectedStasi;
    private DateTime? _moveToDate = DateTime.Today.AddDays(1);
    public ICommand PrintCommand { get; }
    public ObservableCollection<DromologioStasiListItem> Staseis { get; }
        = new();

    public DateTime? SelectedDate
    {
        get => _selectedDate;
        set
        {
            if (!SetProperty(ref _selectedDate, value))
                return;

            LoadDromologio();
        }
    }

    public string OraEnarxisText
    {
        get => _oraEnarxisText;
        set => SetProperty(ref _oraEnarxisText, value);
    }

    public int DiastimaLepton
    {
        get => _diastimaLepton;
        set => SetProperty(ref _diastimaLepton, value);
    }

    public DromologioStasiListItem? SelectedStasi
    {
        get => _selectedStasi;
        set
        {
            if (!SetProperty(ref _selectedStasi, value))
                return;

            CommandManager.InvalidateRequerySuggested();
        }
    }

    public DateTime? MoveToDate
    {
        get => _moveToDate;
        set => SetProperty(ref _moveToDate, value);
    }

    public int StaseisCount => Staseis.Count;

    public ICommand RefreshCommand { get; }

    public ICommand AutoHoursCommand { get; }

    public ICommand SaveChangesCommand { get; }

    public ICommand MoveSelectedCommand { get; }

    public ICommand PreviousDayCommand { get; }

    public ICommand NextDayCommand { get; }
    public ICommand CompleteSelectedCommand { get; }
    public DromologioViewModel(
    IDromologioService dromologioService,
    DromologioPrintService printService,
    IPrintPreviewService printPreviewService)
    {


        _dromologioService = dromologioService;
        _printService = printService;
        _printPreviewService = printPreviewService;

        RefreshCommand =
            new RelayCommand(_ => LoadDromologio());

        AutoHoursCommand =
            new RelayCommand(_ => ApplyAutomaticHours());

        SaveChangesCommand =
            new RelayCommand(_ => SaveChanges());

        MoveSelectedCommand =
            new RelayCommand(
                _ => MoveSelected(),
                _ => SelectedStasi != null);

        PreviousDayCommand =
            new RelayCommand(_ => ChangeDay(-1));

        NextDayCommand =
            new RelayCommand(_ => ChangeDay(1));

        PrintCommand =
            new RelayCommand(_ => PrintDromologio());

        CompleteSelectedCommand =
    new RelayCommand(
        _ => CompleteSelected(),
        _ => SelectedStasi != null);

        LoadDromologio();
    }


    private void CompleteSelected()
    {
        if (SelectedStasi == null)
            return;

        var result = MessageBox.Show(
            $"Να ολοκληρωθεί η στάση του πελάτη \"{SelectedStasi.Pelatis}\";",
            "Τέλος στάσης",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        var window = new CompleteStopWindow
        {
            Owner = Application.Current.MainWindow
        };

        if (window.ShowDialog() != true)
            return;

        try
        {
            _dromologioService.CompleteStop(
                SelectedStasi.DromologioStasiId,
                window.PosoPouEispraktike,
                window.SxolioOloklirosis);

            SelectedStasi = null;

            LoadDromologio();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η ολοκλήρωση απέτυχε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
    public void LoadDromologio()
    {
        if (!SelectedDate.HasValue)
            return;

        try
        {
            DateOnly date =
                DateOnly.FromDateTime(SelectedDate.Value);

            var dromologio =
                _dromologioService.GetOrCreateByDate(date);

            OraEnarxisText =
                dromologio.OraEnarxis.ToString("HH:mm");

            DiastimaLepton =
                dromologio.DiastimaLepton;

            Staseis.Clear();

            foreach (var stasi in
                     _dromologioService.GetStopsByDate(date))
            {
                Staseis.Add(stasi);
            }

            OnPropertyChanged(nameof(StaseisCount));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση του δρομολογίου.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void PrintDromologio()
    {
        if (!SelectedDate.HasValue)
        {
            MessageBox.Show(
                "Επίλεξε ημερομηνία δρομολογίου.",
                "Εκτύπωση",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        if (Staseis.Count == 0)
        {
            MessageBox.Show(
                "Το συγκεκριμένο δρομολόγιο δεν έχει στάσεις.",
                "Εκτύπωση",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        try
        {
            DateOnly date =
                DateOnly.FromDateTime(SelectedDate.Value);

            var document =
                _printService.BuildDocument(
                    date,
                    Staseis);

            _printPreviewService.Show(
                document,
                $"Δρομολόγιο {date:dd-MM-yyyy}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η δημιουργία της εκτύπωσης.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
    private void ApplyAutomaticHours()
    {
        TimeOnly? start = ParseTime(OraEnarxisText);

        if (start == null)
        {
            MessageBox.Show(
                "Η ώρα έναρξης πρέπει να έχει μορφή όπως 08:00.",
                "Δρομολόγιο",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        if (DiastimaLepton <= 0)
        {
            MessageBox.Show(
                "Το διάστημα πρέπει να είναι μεγαλύτερο από μηδέν.",
                "Δρομολόγιο",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        RecalculateOrderAndHours();
    }

    private void SaveChanges()
    {
        try
        {
            for (int i = 0; i < Staseis.Count; i++)
            {
                var stasi = Staseis[i];

                stasi.Seira = i + 1;

                _dromologioService.UpdateStopOrder(
                    stasi.DromologioStasiId,
                    stasi.Seira,
                    stasi.Ora);
            }

            MessageBox.Show(
                "Οι αλλαγές του δρομολογίου αποθηκεύτηκαν.",
                "Δρομολόγιο",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            LoadDromologio();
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

    private void MoveSelected()
    {
        if (SelectedStasi == null)
            return;

        if (!MoveToDate.HasValue)
        {
            MessageBox.Show(
                "Επίλεξε τη νέα ημερομηνία.",
                "Μεταφορά στάσης",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        try
        {
            DateOnly newDate =
                DateOnly.FromDateTime(MoveToDate.Value);

            _dromologioService.MoveStopToDate(
                SelectedStasi.DromologioStasiId,
                newDate);

            MessageBox.Show(
                $"Η στάση μεταφέρθηκε στο δρομολόγιο της {newDate:dd/MM/yyyy}.",
                "Μεταφορά στάσης",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            SelectedStasi = null;
            LoadDromologio();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Η μεταφορά απέτυχε.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ChangeDay(int days)
    {
        DateTime current =
            SelectedDate ?? DateTime.Today;

        SelectedDate =
            current.AddDays(days);
    }

    private void RefreshCollection()
    {
        var items = Staseis.ToList();

        Staseis.Clear();

        foreach (var item in items)
        {
            Staseis.Add(item);
        }

        OnPropertyChanged(nameof(StaseisCount));
    }

    private static TimeOnly? ParseTime(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        string[] formats =
        {
            "H:mm",
            "HH:mm"
        };

        return TimeOnly.TryParseExact(
            value.Trim(),
            formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out TimeOnly time)
            ? time
            : null;
    }

    public void MoveStasi(
    DromologioStasiListItem draggedStasi,
    DromologioStasiListItem targetStasi)
    {
        if (draggedStasi == null ||
            targetStasi == null ||
            ReferenceEquals(draggedStasi, targetStasi))
        {
            return;
        }

        int oldIndex = Staseis.IndexOf(draggedStasi);
        int newIndex = Staseis.IndexOf(targetStasi);

        if (oldIndex < 0 || newIndex < 0)
            return;

        Staseis.Move(oldIndex, newIndex);

        RecalculateOrderAndHours();
    }

    private void RecalculateOrderAndHours()
    {
        TimeOnly? start = ParseTime(OraEnarxisText);

        for (int i = 0; i < Staseis.Count; i++)
        {
            Staseis[i].Seira = i + 1;

            if (start.HasValue && DiastimaLepton > 0)
            {
                Staseis[i].Ora =
                    start.Value.AddMinutes(
                        i * DiastimaLepton);
            }
        }

        RefreshCollection();
    }
}