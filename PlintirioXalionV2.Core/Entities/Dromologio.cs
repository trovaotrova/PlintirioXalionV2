namespace PlintirioXalionV2.Core.Entities;

public class Dromologio
{
    public int DromologioId { get; set; }

    public DateOnly Imerominia { get; set; }

    public TimeOnly OraEnarxis { get; set; }

    public int DiastimaLepton { get; set; }

    public string? Sxolio { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<DromologioStasi> Staseis { get; set; }
        = new List<DromologioStasi>();
}