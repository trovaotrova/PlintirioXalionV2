using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.Core.Entities;

public class Paraggelia
{
    public KatastasiParaggelias Katastasi { get; set; }
    = KatastasiParaggelias.AnamoniMetrisis;
    public int ParaggeliaId { get; set; }

    public int PelatisId { get; set; }

    public string KodikosXalion { get; set; } = string.Empty;

    public DateOnly ImerominiaParalavis { get; set; }

    public int DilomenaTemaxia { get; set; }

    public bool ProorizetaiGiaFylaxi { get; set; }

    public decimal Ekptosi { get; set; }

    public string? Paratiriseis { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation

    public Pelatis? Pelatis { get; set; }

    public ICollection<Xali> Xalia { get; set; }
        = new List<Xali>();

    public ICollection<Pliromi> Pliromes { get; set; }
        = new List<Pliromi>();

    public ICollection<Katagrafi> Katagrafes { get; set; }
        = new List<Katagrafi>();
}