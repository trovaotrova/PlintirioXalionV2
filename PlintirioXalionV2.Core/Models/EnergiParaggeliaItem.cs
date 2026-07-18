namespace PlintirioXalionV2.Core.Models;

public class EnergiParaggeliaItem
{
    public int ParaggeliaId { get; set; }

    public int PelatisId { get; set; }

    public string KodikosXalion { get; set; } = string.Empty;

    public int SynolikaTemaxia { get; set; }

    public int TemaxiaSeFylaxi { get; set; }

    public decimal SynolikaTetragonika { get; set; }

    public decimal SynolikoPoso { get; set; }

    public decimal Pliromeno { get; set; }

    public decimal Ypoloipo =>
        Math.Max(0, SynolikoPoso - Pliromeno);

    public string ProvoliXalion
    {
        get
        {
            string result = $"Π{SynolikaTemaxia}";

            if (TemaxiaSeFylaxi > 0)
            {
                result += $" Φ{TemaxiaSeFylaxi}";
            }

            return result;
        }
    }

    public string Provoli =>
        $"{KodikosXalion}   {ProvoliXalion}   Υπόλοιπο: {Ypoloipo:N2} €";
}