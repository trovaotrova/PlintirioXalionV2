namespace PlintirioXalionV2.Core.Entities;

public class Pliromi
{
    public int PliromiId { get; set; }

    public int ParaggeliaId { get; set; }

    public decimal Poso { get; set; }

    public DateTime ImerominiaPliromis { get; set; }

    public string? TroposPliromis { get; set; }

    public string? Paratiriseis { get; set; }

    public Paraggelia? Paraggelia { get; set; }
}