using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.Core.Models;

public class KatagrafiListItem
{
    public int KatagrafiId { get; set; }

    public int PelatisId { get; set; }

    public int? ParaggeliaId { get; set; }

    public string Pelatis { get; set; } = string.Empty;

    public string Tilefono { get; set; } = string.Empty;

    public string Perioxi { get; set; } = string.Empty;

    public TyposKatagrafis TyposKatagrafis { get; set; }

    public KatastasiKatagrafis Katastasi { get; set; }

    public DateTime ImerominiaKlisis { get; set; }

    public DateOnly? ZitoumeniImerominia { get; set; }

    public TimeOnly? ZitoumeniOra { get; set; }

    public string Sxolio { get; set; } = string.Empty;

    public string KodikosXalion { get; set; } = string.Empty;

    public string ProvoliXalion { get; set; } = string.Empty;

    public bool TheleiApodeixi { get; set; }

    public bool IsSelected { get; set; }

    public string TyposProvoli =>
        TyposKatagrafis == TyposKatagrafis.Paralavi
            ? "Παραλαβή"
            : "Παράδοση";

    public string KatastasiProvoli =>
        Katastasi switch
        {
            KatastasiKatagrafis.Ekkremis => "Εκκρεμής",
            KatastasiKatagrafis.SeDromologio => "Σε δρομολόγιο",
            KatastasiKatagrafis.Olokliromeni => "Ολοκληρωμένη",
            KatastasiKatagrafis.Akyromeni => "Ακυρωμένη",
            _ => string.Empty
        };

    public string ZitoumeniImerominiaProvoli =>
        ZitoumeniImerominia?.ToString("dd/MM/yyyy") ?? "—";

    public string ZitoumeniOraProvoli =>
        ZitoumeniOra?.ToString("HH:mm") ?? "—";

    public string KodikosKaiXalia =>
        TyposKatagrafis == TyposKatagrafis.Paradosi
            ? $"{KodikosXalion} {ProvoliXalion}".Trim()
            : "ΠΑΡΑΛΑΒΗ";
}