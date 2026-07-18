namespace PlintirioXalionV2.Core.Models;

public class ParaggeliaXaliDetailsItem
{
    public int XaliId { get; set; }

    public int Arithmos { get; set; }

    public string Perigrafi { get; set; } = string.Empty;

    public decimal Platos { get; set; }

    public decimal Mikos { get; set; }

    public decimal Tetragonika { get; set; }

    public decimal TimiAnaTm { get; set; }

    public bool SeFylaxi { get; set; }

    public decimal TimiFylaxisAnaTm { get; set; }

    public decimal PosoPlisimatos { get; set; }

    public decimal PosoFylaxis { get; set; }

    public decimal SynolikoPoso =>
        PosoPlisimatos + PosoFylaxis;

    public string FylaxiProvoli =>
        SeFylaxi ? "Ναι" : "Όχι";

    public string Paratiriseis { get; set; } = string.Empty;
}