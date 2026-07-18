using PlintirioXalionV2.Core.Enums;
namespace PlintirioXalionV2.Core.Models;

public class XaliMeasurementInput
{
    public decimal Platos { get; set; }
    public TyposTemaxiou TyposTemaxiou { get; set; }
    = TyposTemaxiou.Xali;
    public decimal Mikos { get; set; }

    public decimal TimiAnaTm { get; set; }

    public decimal TimiFylaxisAnaTm { get; set; }

    public string? Perigrafi { get; set; }

    public string? Paratiriseis { get; set; }
    public int? XaliId { get; set; }
}