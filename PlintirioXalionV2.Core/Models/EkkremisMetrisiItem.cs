namespace PlintirioXalionV2.Core.Models;

public class EkkremisMetrisiItem
{
    public int ParaggeliaId { get; set; }

    public int PelatisId { get; set; }

    public string KodikosXalion { get; set; } = string.Empty;

    public string Pelatis { get; set; } = string.Empty;

    public string Tilefono { get; set; } = string.Empty;

    public string Perioxi { get; set; } = string.Empty;

    public int DilomenaTemaxia { get; set; }

    public bool ProorizetaiGiaFylaxi { get; set; }

    public DateOnly ImerominiaParalavis { get; set; }

    public string ProvoliTemaxion =>
        ProorizetaiGiaFylaxi
            ? $"Φ{DilomenaTemaxia}"
            : $"Π{DilomenaTemaxia}";

    public string Provoli =>
        $"{KodikosXalion} {ProvoliTemaxion} — {Pelatis}";
}