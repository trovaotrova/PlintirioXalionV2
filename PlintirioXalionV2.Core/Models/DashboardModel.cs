namespace PlintirioXalionV2.Core.Models;

public class DashboardModel
{
    public int EkkremeisKatagrafes { get; set; }

    public int SimerinesStaseis { get; set; }

    public int EkkremeisMetriseis { get; set; }

    public decimal SynolikesOfeiles { get; set; }

    public List<DashboardOfiliItem> Ofeiles { get; set; }
        = new();

    public List<DashboardDromologioItem> EpomenaDromologia { get; set; }
        = new();
}