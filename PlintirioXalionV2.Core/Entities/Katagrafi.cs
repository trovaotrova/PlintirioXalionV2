using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.Core.Entities;

public class Katagrafi
{

    public TyposKatagrafis TyposKatagrafis { get; set; }

    public KatastasiKatagrafis Katastasi { get; set; }
        = KatastasiKatagrafis.Ekkremis;
    public int KatagrafiId { get; set; }

    public int PelatisId { get; set; }

    public int? ParaggeliaId { get; set; }

    

    public DateTime ImerominiaKlisis { get; set; }

    public DateOnly? ZitoumeniImerominia { get; set; }

    public TimeOnly? ZitoumeniOra { get; set; }

    public string? EnallaktikiPerioxi { get; set; }

    public string? EnallaktikiDiefthinsi { get; set; }

    public bool TheleiApodeixi { get; set; }

    public string? Sxolio { get; set; }

    

    public DateTime? ImerominiaOloklirosis { get; set; }

    public string? SxolioOloklirosis { get; set; }

    public DateTime CreatedAt { get; set; }

    public Pelatis? Pelatis { get; set; }

    public Paraggelia? Paraggelia { get; set; }

    public ICollection<DromologioStasi> Staseis { get; set; }
        = new List<DromologioStasi>();
}