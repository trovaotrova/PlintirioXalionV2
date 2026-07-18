namespace PlintirioXalionV2.Core.Models;

public class DashboardDromologioItem
{
    public DateOnly Imerominia { get; set; }

    public int Staseis { get; set; }

    public string ImerominiaProvoli =>
        Imerominia.ToString("dd/MM/yyyy");

    public string Perigrafi =>
        $"{ImerominiaProvoli} — {Staseis} στάσεις";
}