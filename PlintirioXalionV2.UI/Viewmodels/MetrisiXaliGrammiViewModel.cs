using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.UI.ViewModels;

public class MetrisiXaliGrammiViewModel : BaseViewModel
{
    private int _arithmos;
    private string _perigrafi = string.Empty;
    private decimal _platos;
    private decimal _mikos;
    private decimal _timiAnaTm;
    private decimal _timiFylaxisAnaTm;
    private string _paratiriseis = string.Empty;

    public int Arithmos
    {
        get => _arithmos;
        set => SetProperty(ref _arithmos, value);
    }

    public string Perigrafi
    {
        get => _perigrafi;
        set => SetProperty(ref _perigrafi, value);
    }

    public decimal Platos
    {
        get => _platos;
        set
        {
            if (!SetProperty(ref _platos, value))
                return;

            NotifyCalculations();
        }
    }
    private int? _xaliId;

    public int? XaliId
    {
        get => _xaliId;
        set => SetProperty(ref _xaliId, value);
    }
    public decimal Mikos
    {
        get => _mikos;
        set
        {
            if (!SetProperty(ref _mikos, value))
                return;

            NotifyCalculations();
        }
    }

    public decimal TimiAnaTm
    {
        get => _timiAnaTm;
        set
        {
            if (!SetProperty(ref _timiAnaTm, value))
                return;

            NotifyCalculations();
        }
    }

    public decimal TimiFylaxisAnaTm
    {
        get => _timiFylaxisAnaTm;
        set
        {
            if (!SetProperty(ref _timiFylaxisAnaTm, value))
                return;

            NotifyCalculations();
        }
    }

    public string Paratiriseis
    {
        get => _paratiriseis;
        set => SetProperty(ref _paratiriseis, value);
    }

    public decimal Tetragonika =>
        Math.Round(Platos * Mikos, 2);

    public decimal PosoPlisimatos =>
        Math.Round(Tetragonika * TimiAnaTm, 2);

    public decimal PosoFylaxis =>
        Math.Round(Tetragonika * TimiFylaxisAnaTm, 2);

    public decimal SynolikoPoso =>
        PosoPlisimatos + PosoFylaxis;

    private void NotifyCalculations()
    {
        OnPropertyChanged(nameof(Tetragonika));
        OnPropertyChanged(nameof(PosoPlisimatos));
        OnPropertyChanged(nameof(PosoFylaxis));
        OnPropertyChanged(nameof(SynolikoPoso));
    }

    private TyposTemaxiou _typosTemaxiou =
    TyposTemaxiou.Xali;

    public TyposTemaxiou TyposTemaxiou
    {
        get => _typosTemaxiou;
        set => SetProperty(
            ref _typosTemaxiou,
            value);
    }
}