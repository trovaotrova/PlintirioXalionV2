namespace PlintirioXalionV2.Core.Models;

public class PelatisHistoryModel
{
    public int PelatisId { get; set; }

    public string Onomateponymo { get; set; } = string.Empty;

    public List<PelatisParaggeliaItem> Paraggelies { get; set; }
        = new();

    public List<KatagrafiHistoryItem> Katagrafes { get; set; }
        = new();

    public decimal SynolikesPliromes =>
        Katagrafes
            .Where(x => x.PosoPouEispraktike.HasValue)
            .Sum(x => x.PosoPouEispraktike!.Value);

    public decimal SynolikiOfili =>
        Paraggelies.Sum(x => x.Ypoloipo);
}