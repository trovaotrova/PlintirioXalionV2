namespace PlintirioXalionV2.Core.Models;

public class PelatisDetailsModel
{
    public int PelatisId { get; set; }

    public string Onomateponymo { get; set; } = string.Empty;

    public string Tilefono1 { get; set; } = string.Empty;

    public string Tilefono2 { get; set; } = string.Empty;

    public string Perioxi { get; set; } = string.Empty;

    public string Diefthinsi { get; set; } = string.Empty;

    public string KatigoriaPerioxis { get; set; } = string.Empty;

    public string Paratiriseis { get; set; } = string.Empty;

    public List<PelatisParaggeliaItem> Paraggelies { get; set; }
        = new();

    public decimal SynolikiOfili =>
        Paraggelies.Sum(x => x.Ypoloipo);
}