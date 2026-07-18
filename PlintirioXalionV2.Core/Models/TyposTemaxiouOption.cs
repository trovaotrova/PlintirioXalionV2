using PlintirioXalionV2.Core.Enums;

namespace PlintirioXalionV2.Core.Models;

public class TyposTemaxiouOption
{
    public TyposTemaxiou Value { get; set; }

    public string Onoma { get; set; } = string.Empty;

    public IReadOnlyList<TyposTemaxiouOption> TypoiTemaxion { get; }
    = new List<TyposTemaxiouOption>
    {
        new()
        {
            Value = TyposTemaxiou.Xali,
            Onoma = "Χαλί"
        },
        new()
        {
            Value = TyposTemaxiou.Pataki,
            Onoma = "Πατάκι"
        },
        new()
        {
            Value = TyposTemaxiou.Diadromos,
            Onoma = "Διάδρομος"
        }
    };
}
