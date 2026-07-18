using Microsoft.EntityFrameworkCore;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Context;

namespace PlintirioXalionV2.Data.Repositories;

public class PelatisRepository : IPelatisRepository
{
    public List<Pelatis> GetAllActive()
    {
        using var db = DbContextFactory.Create();

        return db.Pelates
            .AsNoTracking()
            .Where(p => p.Energos)
            .OrderBy(p => p.Onomateponymo)
            .ToList();
    }

    public Pelatis? GetById(int pelatisId)
    {
        using var db = DbContextFactory.Create();

        return db.Pelates
            .AsNoTracking()
            .FirstOrDefault(p =>
                p.PelatisId == pelatisId);
    }

    public int Add(Pelatis pelatis)
    {
        using var db = DbContextFactory.Create();

        db.Pelates.Add(pelatis);
        db.SaveChanges();

        return pelatis.PelatisId;
    }

    public void Update(Pelatis pelatis)
    {
        using var db = DbContextFactory.Create();

        var existing = db.Pelates
            .FirstOrDefault(p =>
                p.PelatisId == pelatis.PelatisId);

        if (existing == null)
        {
            throw new InvalidOperationException(
                "Ο πελάτης δεν βρέθηκε.");
        }

        existing.Onomateponymo = pelatis.Onomateponymo;
        existing.Tilefono1 = pelatis.Tilefono1;
        existing.Tilefono2 = pelatis.Tilefono2;
        existing.Perioxi = pelatis.Perioxi;
        existing.Diefthinsi = pelatis.Diefthinsi;
        existing.KatigoriaPerioxis =
            pelatis.KatigoriaPerioxis;
        existing.Paratiriseis = pelatis.Paratiriseis;

        db.SaveChanges();
    }

    public void Deactivate(int pelatisId)
    {
        using var db = DbContextFactory.Create();

        var pelatis = db.Pelates
            .FirstOrDefault(p =>
                p.PelatisId == pelatisId);

        if (pelatis == null)
            return;

        pelatis.Energos = false;

        db.SaveChanges();
    }
    public PelatisDetailsModel? GetDetails(int pelatisId)
    {
        using var db = DbContextFactory.Create();

        var pelatis = db.Pelates
            .AsNoTracking()
            .Include(p => p.Paraggelies)
                .ThenInclude(p => p.Xalia)
            .Include(p => p.Paraggelies)
                .ThenInclude(p => p.Pliromes)
            .FirstOrDefault(p =>
                p.PelatisId == pelatisId);

        if (pelatis == null)
            return null;

        var paraggelies = pelatis.Paraggelies
            .OrderByDescending(p => p.ParaggeliaId)
            .Select(p =>
            {
                decimal synolo = p.Xalia.Sum(x =>
                {
                    decimal tetragonika =
                        x.Posotita *
                        x.Platos *
                        x.Mikos;

                    decimal plisi =
                        tetragonika *
                        x.TimiAnaTm;

                    decimal fylaxi =
                        x.SeFylaxi
                            ? tetragonika *
                              x.TimiFylaxisAnaTm
                            : 0;

                    return plisi + fylaxi;
                });

                return new PelatisParaggeliaItem
                {
                    ParaggeliaId = p.ParaggeliaId,

                    KodikosXalion =
                        p.KodikosXalion,

                    ImerominiaParalavis =
                        p.ImerominiaParalavis,

                    Temaxia =
                        p.Xalia.Sum(x => x.Posotita),

                    TemaxiaSeFylaxi =
                        p.Xalia
                            .Where(x => x.SeFylaxi)
                            .Sum(x => x.Posotita),

                    Tetragonika =
                        p.Xalia.Sum(x =>
                            x.Posotita *
                            x.Platos *
                            x.Mikos),

                    SynolikoPoso =
                        Math.Max(0, synolo - p.Ekptosi),

                    Pliromeno =
                        p.Pliromes.Sum(x => x.Poso),

                    Katastasi =
                        p.Katastasi
                };
            })
            .ToList();

        return new PelatisDetailsModel
        {
            PelatisId = pelatis.PelatisId,
            Onomateponymo = pelatis.Onomateponymo,
            Tilefono1 = pelatis.Tilefono1,
            Tilefono2 = pelatis.Tilefono2 ?? string.Empty,
            Perioxi = pelatis.Perioxi ?? string.Empty,
            Diefthinsi = pelatis.Diefthinsi ?? string.Empty,
            KatigoriaPerioxis =
                pelatis.KatigoriaPerioxis,
            Paratiriseis =
                pelatis.Paratiriseis ?? string.Empty,
            Paraggelies = paraggelies
        };
    }
    public PelatisHistoryModel? GetHistory(int pelatisId)
    {
        using var db = DbContextFactory.Create();

        var pelatis = db.Pelates
            .AsNoTracking()
            .Include(p => p.Paraggelies)
                .ThenInclude(p => p.Xalia)
            .Include(p => p.Paraggelies)
                .ThenInclude(p => p.Pliromes)
            .Include(p => p.Katagrafes)
                .ThenInclude(k => k.Paraggelia)
                    .ThenInclude(p => p!.Xalia)
            .Include(p => p.Katagrafes)
                .ThenInclude(k => k.Staseis)
            .FirstOrDefault(p =>
                p.PelatisId == pelatisId);

        if (pelatis == null)
            return null;

        var paraggelies = pelatis.Paraggelies
            .OrderByDescending(p => p.ImerominiaParalavis)
            .ThenByDescending(p => p.ParaggeliaId)
            .Select(p =>
            {
                decimal synolikoPosoPrinEkptosi =
                    p.Xalia.Sum(x =>
                    {
                        decimal tetragonika =
                            x.Posotita *
                            x.Platos *
                            x.Mikos;

                        decimal posoPlisimatos =
                            tetragonika *
                            x.TimiAnaTm;

                        decimal posoFylaxis =
                            x.SeFylaxi
                                ? tetragonika *
                                  x.TimiFylaxisAnaTm
                                : 0;

                        return posoPlisimatos + posoFylaxis;
                    });

                return new PelatisParaggeliaItem
                {
                    ParaggeliaId = p.ParaggeliaId,
                    KodikosXalion = p.KodikosXalion,
                    ImerominiaParalavis =
                        p.ImerominiaParalavis,

                    Temaxia =
                        p.Xalia.Sum(x => x.Posotita),

                    TemaxiaSeFylaxi =
                        p.Xalia
                            .Where(x => x.SeFylaxi)
                            .Sum(x => x.Posotita),

                    Tetragonika =
                        p.Xalia.Sum(x =>
                            x.Posotita *
                            x.Platos *
                            x.Mikos),

                    SynolikoPoso =
                        Math.Max(
                            0,
                            synolikoPosoPrinEkptosi -
                            p.Ekptosi),

                    Pliromeno =
                        p.Pliromes.Sum(x => x.Poso),

                    Katastasi = p.Katastasi
                };
            })
            .ToList();

        var katagrafes = pelatis.Katagrafes
            .OrderByDescending(k =>
                k.ImerominiaOloklirosis ??
                k.ImerominiaKlisis)
            .Select(k =>
            {
                int temaxia =
                    k.Paraggelia?.Xalia
                        .Sum(x => x.Posotita) ?? 0;

                int temaxiaFylaxis =
                    k.Paraggelia?.Xalia
                        .Where(x => x.SeFylaxi)
                        .Sum(x => x.Posotita) ?? 0;

                string kodikosKaiXalia;

                if (k.TyposKatagrafis ==
                    Core.Enums.TyposKatagrafis.Paralavi)
                {
                    kodikosKaiXalia = "ΠΑΡΑΛΑΒΗ";
                }
                else
                {
                    string kodikos =
                        k.Paraggelia?.KodikosXalion
                        ?? string.Empty;

                    kodikosKaiXalia =
                        $"{kodikos} Π{temaxia}";

                    if (temaxiaFylaxis > 0)
                    {
                        kodikosKaiXalia +=
                            $" Φ{temaxiaFylaxis}";
                    }
                }

                var latestStop = k.Staseis
                    .OrderByDescending(s =>
                        s.ImerominiaOloklirosis)
                    .FirstOrDefault();

                return new KatagrafiHistoryItem
                {
                    KatagrafiId = k.KatagrafiId,
                    Pelatis = pelatis.Onomateponymo,
                    Tilefono = pelatis.Tilefono1,
                    KodikosKaiXalia =
                        kodikosKaiXalia.Trim(),

                    TyposKatagrafis =
                        k.TyposKatagrafis,

                    Katastasi =
                        k.Katastasi,

                    ImerominiaKlisis =
                        k.ImerominiaKlisis,

                    ImerominiaOloklirosis =
                        k.ImerominiaOloklirosis,

                    Sxolio =
                        k.Sxolio ?? string.Empty,

                    SxolioOloklirosis =
                        k.SxolioOloklirosis
                        ?? string.Empty,

                    PosoPouEispraktike =
                        latestStop?.PosoPouEispraktike
                };
            })
            .ToList();

        return new PelatisHistoryModel
        {
            PelatisId = pelatis.PelatisId,
            Onomateponymo = pelatis.Onomateponymo,
            Paraggelies = paraggelies,
            Katagrafes = katagrafes
        };
    }
}