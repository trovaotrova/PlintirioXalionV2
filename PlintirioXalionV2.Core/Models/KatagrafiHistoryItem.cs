using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.Core.Models;

public class KatagrafiHistoryItem
{
    public int KatagrafiId { get; set; }

    public string Pelatis { get; set; } = string.Empty;

    public string Tilefono { get; set; } = string.Empty;

    public string KodikosKaiXalia { get; set; } = string.Empty;

    public TyposKatagrafis TyposKatagrafis { get; set; }

    public KatastasiKatagrafis Katastasi { get; set; }

    public DateTime ImerominiaKlisis { get; set; }

    public DateTime? ImerominiaOloklirosis { get; set; }

    public string Sxolio { get; set; } = string.Empty;

    public string SxolioOloklirosis { get; set; } = string.Empty;

    public decimal? PosoPouEispraktike { get; set; }

    public bool IsSelected { get; set; }

    public string TyposProvoli =>
        TyposKatagrafis == TyposKatagrafis.Paralavi
            ? "Παραλαβή"
            : "Παράδοση";

    public string KatastasiProvoli =>
        Katastasi switch
        {
            KatastasiKatagrafis.Olokliromeni => "Ολοκληρωμένη",
            KatastasiKatagrafis.Akyromeni => "Ακυρωμένη",
            _ => string.Empty
        };

    public string ImerominiaOloklirosisProvoli =>
        ImerominiaOloklirosis?.ToString("dd/MM/yyyy HH:mm") ?? "—";

    public string PosoProvoli =>
        PosoPouEispraktike.HasValue
            ? $"{PosoPouEispraktike.Value:N2} €"
            : "—";
}