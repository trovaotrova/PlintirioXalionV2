using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.Core.Models;

public class PelatisParaggeliaItem
{
    public int ParaggeliaId { get; set; }

    public string KodikosXalion { get; set; } = string.Empty;

    public DateOnly ImerominiaParalavis { get; set; }

    public int Temaxia { get; set; }

    public int TemaxiaSeFylaxi { get; set; }

    public decimal Tetragonika { get; set; }

    public decimal SynolikoPoso { get; set; }

    public decimal Pliromeno { get; set; }

    public KatastasiParaggelias Katastasi { get; set; }

    public decimal Ypoloipo =>
        Math.Max(0, SynolikoPoso - Pliromeno);

    public string ProvoliXalion
    {
        get
        {
            if (Temaxia <= 0)
                return "Αναμονή μέτρησης";

            string result = $"Π{Temaxia}";

            if (TemaxiaSeFylaxi > 0)
            {
                result += $" Φ{TemaxiaSeFylaxi}";
            }

            return result;
        }
    }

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

    public string ImerominiaProvoli =>
        ImerominiaParalavis.ToString("dd/MM/yyyy");
}