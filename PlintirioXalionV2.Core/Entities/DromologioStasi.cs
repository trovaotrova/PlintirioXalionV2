namespace PlintirioXalionV2.Core.Entities;

public class DromologioStasi
{
    public int DromologioStasiId { get; set; }

    public int DromologioId { get; set; }

    public int KatagrafiId { get; set; }

    public int Seira { get; set; }

    public TimeOnly? Ora { get; set; }

    public string? SxolioDromologiou { get; set; }

    public bool Oloklirothike { get; set; }

    public decimal? PosoPouEispraktike { get; set; }

    public string? SxolioOloklirosis { get; set; }

    public DateTime? ImerominiaOloklirosis { get; set; }

    public DateTime CreatedAt { get; set; }

    public Dromologio? Dromologio { get; set; }

    public Katagrafi? Katagrafi { get; set; }
}