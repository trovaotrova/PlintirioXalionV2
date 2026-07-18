namespace PlintirioXalionV2.Core.Entities;

public class Pelatis
{
    public int PelatisId { get; set; }

    public string Onomateponymo { get; set; } = string.Empty;

    public string Tilefono1 { get; set; } = string.Empty;

    public string? Tilefono2 { get; set; }

    public string? Perioxi { get; set; }

    public string? Diefthinsi { get; set; }

    public string KatigoriaPerioxis { get; set; } = "Χωριό";

    public string? Paratiriseis { get; set; }

    public bool Energos { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation Properties

    public ICollection<Paraggelia> Paraggelies { get; set; }
        = new List<Paraggelia>();

    public ICollection<Katagrafi> Katagrafes { get; set; }
        = new List<Katagrafi>();
}