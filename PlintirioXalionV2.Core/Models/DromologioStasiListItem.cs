namespace PlintirioXalionV2.Core.Models;

public class DromologioStasiListItem
{
    public int DromologioStasiId { get; set; }

    public int KatagrafiId { get; set; }

    public int Seira { get; set; }

    public TimeOnly? Ora { get; set; }

    public string KodikosKaiXalia { get; set; } = string.Empty;

    public string Pelatis { get; set; } = string.Empty;

    public string Tilefono { get; set; } = string.Empty;

    public string Perioxi { get; set; } = string.Empty;

    public string Diefthinsi { get; set; } = string.Empty;

    public string Sxolio { get; set; } = string.Empty;

    public string OraProvoli =>
        Ora?.ToString("HH:mm") ?? "—";
    public string OraText
    {
        get => Ora?.ToString("HH:mm") ?? string.Empty;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Ora = null;
                return;
            }

            if (TimeOnly.TryParse(value, out TimeOnly parsed))
            {
                Ora = parsed;
            }
        }
    }
}
