using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.Core.Models;

public class ParaggeliaDetailsModel
{
    public int ParaggeliaId { get; set; }

    public string KodikosXalion { get; set; } = string.Empty;

    public string Pelatis { get; set; } = string.Empty;

    public DateOnly ImerominiaParalavis { get; set; }

    public KatastasiParaggelias Katastasi { get; set; }

    public decimal Ekptosi { get; set; }

    public decimal Pliromeno { get; set; }

    public string Paratiriseis { get; set; } = string.Empty;

    public List<ParaggeliaXaliDetailsItem> Xalia { get; set; }
        = new();

    public decimal SynolikaTetragonika =>
        Xalia.Sum(x => x.Tetragonika);

    public decimal SynolikoPosoPrinEkptosi =>
        Xalia.Sum(x => x.SynolikoPoso);

    public decimal TelikoPoso =>
        Math.Max(0, SynolikoPosoPrinEkptosi - Ekptosi);

    public decimal Ypoloipo =>
        Math.Max(0, TelikoPoso - Pliromeno);

    public string KatastasiProvoli =>
        Katastasi switch
        {
            KatastasiParaggelias.AnamoniMetrisis =>
                "Αναμονή μέτρησης",

            KatastasiParaggelias.SeEpexergasia =>
                "Σε επεξεργασία",

            KatastasiParaggelias.Etoimi =>
                "Έτοιμη",

            KatastasiParaggelias.SeFylaxi =>
                "Σε φύλαξη",

            KatastasiParaggelias.Paradothike =>
                "Παραδόθηκε",

            _ => string.Empty
        };
}