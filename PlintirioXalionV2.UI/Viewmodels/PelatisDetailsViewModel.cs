using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Services.Interfaces;
using PlintirioXalionV2.UI.Commands;
using PlintirioXalionV2.UI.Views;

namespace PlintirioXalionV2.UI.ViewModels;

public class PelatisDetailsViewModel : BaseViewModel
{
    private readonly IPelatisService _pelatisService;
    private readonly IParaggeliaService _paraggeliaService;

    private readonly int _pelatisId;

    private PelatisDetailsModel? _details;
    private PelatisParaggeliaItem? _selectedParaggelia;

    public ObservableCollection<PelatisParaggeliaItem> Paraggelies { get; }
        = new();

    public PelatisDetailsModel? Details
    {
        get => _details;
        private set
        {
            if (!SetProperty(ref _details, value))
                return;

            OnPropertyChanged(nameof(Onomateponymo));
            OnPropertyChanged(nameof(Tilefona));
            OnPropertyChanged(nameof(Topothesia));
            OnPropertyChanged(nameof(KatigoriaPerioxis));
            OnPropertyChanged(nameof(Paratiriseis));
            OnPropertyChanged(nameof(SynolikiOfili));
        }
    }

    public PelatisParaggeliaItem? SelectedParaggelia
    {
        get => _selectedParaggelia;
        set
        {
            if (!SetProperty(ref _selectedParaggelia, value))
                return;

            CommandManager.InvalidateRequerySuggested();
        }
    }

    public string Onomateponymo =>
        Details?.Onomateponymo ?? string.Empty;

    public string Tilefona
    {
        get
        {
            if (Details == null)
                return string.Empty;

            return string.Join(
                " / ",
                new[]
                {
                    Details.Tilefono1,
                    Details.Tilefono2
                }
                .Where(x => !string.IsNullOrWhiteSpace(x)));
        }
    }

    public string Topothesia
    {
        get
        {
            if (Details == null)
                return string.Empty;

            return string.Join(
                " — ",
                new[]
                {
                    Details.Perioxi,
                    Details.Diefthinsi
                }
                .Where(x => !string.IsNullOrWhiteSpace(x)));
        }
    }

    public string KatigoriaPerioxis =>
        Details?.KatigoriaPerioxis ?? string.Empty;

    public string Paratiriseis =>
        Details?.Paratiriseis ?? string.Empty;

    public decimal SynolikiOfili =>
        Details?.SynolikiOfili ?? 0;

    public int ParaggeliesCount =>
        Paraggelies.Count;

    public ICommand RefreshCommand { get; }

    public ICommand NewReceiptCommand { get; }

    public ICommand PaymentCommand { get; }

    public ICommand OrderDetailsCommand { get; }

    public ICommand CustomerHistoryCommand { get; }

    public PelatisDetailsViewModel(
        IPelatisService pelatisService,
        IParaggeliaService paraggeliaService,
        int pelatisId)
    {
        _pelatisService = pelatisService;
        _paraggeliaService = paraggeliaService;
        _pelatisId = pelatisId;

        RefreshCommand =
            new RelayCommand(_ => Load());

        NewReceiptCommand =
            new RelayCommand(_ => OpenNewReceipt());

        PaymentCommand =
            new RelayCommand(
                _ => OpenPayment(),
                _ => SelectedParaggelia != null);

        OrderDetailsCommand =
            new RelayCommand(
                _ => OpenOrderDetails(),
                _ => SelectedParaggelia != null);

        CustomerHistoryCommand =
            new RelayCommand(_ => OpenCustomerHistory());

        Load();
    }

    public void Load()
    {
        try
        {
            Details =
                _pelatisService.GetDetails(_pelatisId);

            if (Details == null)
            {
                MessageBox.Show(
                    "Ο πελάτης δεν βρέθηκε.",
                    "Καρτέλα πελάτη",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            Paraggelies.Clear();

            foreach (var paraggelia in Details.Paraggelies)
            {
                Paraggelies.Add(paraggelia);
            }

            SelectedParaggelia = null;

            OnPropertyChanged(nameof(ParaggeliesCount));
            OnPropertyChanged(nameof(SynolikiOfili));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Δεν ήταν δυνατή η φόρτωση της καρτέλας πελάτη.\n\n{ex.Message}",
                "Σφάλμα",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void OpenNewReceipt()
    {
        var pelatis =
            _pelatisService.GetById(_pelatisId);

        if (pelatis == null)
            return;

        var viewModel =
            new NeaParalaviXalionViewModel(
                _paraggeliaService,
                pelatis);

        var window =
            new NeaParalaviXalionWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

        if (window.ShowDialog() == true)
        {
            Load();
        }
    }

    private void OpenPayment()
    {
        if (SelectedParaggelia == null)
            return;

        var viewModel =
            new PaymentViewModel(
                _paraggeliaService,
                SelectedParaggelia);

        var window =
            new PaymentWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

        bool? result = window.ShowDialog();

        if (result == true)
        {
            Load();

            MessageBox.Show(
                "Η πληρωμή αποθηκεύτηκε επιτυχώς.",
                "Καταχώρηση πληρωμής",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private void OpenOrderDetails()
    {
        if (SelectedParaggelia == null)
            return;

        var viewModel =
            new ParaggeliaDetailsViewModel(
                _paraggeliaService,
                SelectedParaggelia.ParaggeliaId);

        var window =
            new ParaggeliaDetailsWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

        window.ShowDialog();

        Load();
    }
    private void OpenCustomerHistory()
    {
        var viewModel =
            new PelatisHistoryViewModel(
                _pelatisService,
                _paraggeliaService,
                _pelatisId);

        var window =
            new PelatisHistoryWindow(viewModel)
            {
                Owner = Application.Current.MainWindow
            };

        window.ShowDialog();

        Load();
    }
}