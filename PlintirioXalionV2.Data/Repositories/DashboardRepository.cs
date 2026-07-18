using Microsoft.EntityFrameworkCore;
using PlintirioXalionV2.Core.Enums;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Context;

namespace PlintirioXalionV2.Data.Repositories;

public class DashboardRepository : IDashboardRepository
{
    public DashboardModel GetDashboard()
    {
        using var db = DbContextFactory.Create();

        DateOnly simera =
            DateOnly.FromDateTime(DateTime.Today);

        int ekkremeisKatagrafes = db.Katagrafes
            .Count(x =>
                x.Katastasi ==
                KatastasiKatagrafis.Ekkremis);

        int simerinesStaseis = db.DromologioStaseis
            .Count(x =>
                x.Dromologio != null &&
                x.Dromologio.Imerominia == simera &&
                !x.Oloklirothike);

        int ekkremeisMetriseis = db.Paraggelies
            .Count(x =>
                x.Katastasi ==
                KatastasiParaggelias.AnamoniMetrisis);

        var pelates = db.Pelates
            .AsNoTracking()
            .Include(x => x.Paraggelies)
                .ThenInclude(x => x.Xalia)
            .Include(x => x.Paraggelies)
                .ThenInclude(x => x.Pliromes)
            .Where(x => x.Energos)
            .ToList();

        var ofeiles = pelates
            .Select(p =>
            {
                decimal ofili = p.Paraggelies.Sum(paraggelia =>
                {
                    decimal synoloXalion =
                        paraggelia.Xalia.Sum(x =>
                        {
                            decimal tm =
                                x.Posotita *
                                x.Platos *
                                x.Mikos;

                            decimal plisi =
                                tm * x.TimiAnaTm;

                            decimal fylaxi =
                                x.SeFylaxi
                                    ? tm *
                                      x.TimiFylaxisAnaTm
                                    : 0;

                            return plisi + fylaxi;
                        });

                    decimal teliko =
                        Math.Max(
                            0,
                            synoloXalion -
                            paraggelia.Ekptosi);

                    decimal pliromeno =
                        paraggelia.Pliromes
                            .Sum(x => x.Poso);

                    return Math.Max(
                        0,
                        teliko - pliromeno);
                });

                return new DashboardOfiliItem
                {
                    PelatisId = p.PelatisId,
                    Pelatis = p.Onomateponymo,
                    Tilefono = p.Tilefono1,
                    Perioxi = p.Perioxi ?? string.Empty,
                    Ofili = ofili
                };
            })
            .Where(x => x.Ofili > 0)
            .OrderByDescending(x => x.Ofili)
            .ToList();

        var epomenaDromologia = db.Dromologia
            .AsNoTracking()
            .Where(x => x.Imerominia >= simera)
            .OrderBy(x => x.Imerominia)
            .Select(x => new DashboardDromologioItem
            {
                Imerominia = x.Imerominia,

                Staseis = x.Staseis.Count(s =>
                    !s.Oloklirothike)
            })
            .Where(x => x.Staseis > 0)
            .Take(7)
            .ToList();

        return new DashboardModel
        {
            EkkremeisKatagrafes =
                ekkremeisKatagrafes,

            SimerinesStaseis =
                simerinesStaseis,

            EkkremeisMetriseis =
                ekkremeisMetriseis,

            SynolikesOfeiles =
                ofeiles.Sum(x => x.Ofili),

            Ofeiles = ofeiles,

            EpomenaDromologia =
                epomenaDromologia
        };
    }
}