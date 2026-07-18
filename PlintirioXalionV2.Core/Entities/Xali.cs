using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.Core.Entities;

public class Xali
{
    public TyposTemaxiou TyposTemaxiou { get; set; }
    = TyposTemaxiou.Xali;
    public int XaliId { get; set; }

    public int ParaggeliaId { get; set; }

    public string? Perigrafi { get; set; }

    public int Posotita { get; set; }

    public decimal Platos { get; set; }

    public decimal Mikos { get; set; }

    public decimal TimiAnaTm { get; set; }

    public bool SeFylaxi { get; set; }

    public decimal TimiFylaxisAnaTm { get; set; }

    public string? Paratiriseis { get; set; }

    public Paraggelia? Paraggelia { get; set; }
}