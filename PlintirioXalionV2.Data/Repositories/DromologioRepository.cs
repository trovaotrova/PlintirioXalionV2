using Microsoft.EntityFrameworkCore;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Enums;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Context;

namespace PlintirioXalionV2.Data.Repositories;

public class DromologioRepository : IDromologioRepository
{
    public Dromologio GetOrCreateByDate(DateOnly imerominia)
    {
        using var db = DbContextFactory.Create();

        var existing = db.Dromologia
            .FirstOrDefault(x => x.Imerominia == imerominia);

        if (existing != null)
            return existing;

        var dromologio = new Dromologio
        {
            Imerominia = imerominia,
            OraEnarxis = new TimeOnly(8, 0),
            DiastimaLepton = 15,
            CreatedAt = DateTime.Now
        };

        db.Dromologia.Add(dromologio);
        db.SaveChanges();

        return dromologio;
    }

    public List<DromologioStasiListItem> GetStopsByDate(
    DateOnly imerominia)
    {
        using var db = DbContextFactory.Create();

        var staseis = db.DromologioStaseis
            .AsNoTracking()
            .Include(x => x.Dromologio)
            .Include(x => x.Katagrafi)
                .ThenInclude(x => x!.Pelatis)
            .Include(x => x.Katagrafi)
                .ThenInclude(x => x!.Paraggelia)
                    .ThenInclude(x => x!.Xalia)
            .Where(x =>
                x.Dromologio != null &&
                x.Dromologio.Imerominia == imerominia &&
                !x.Oloklirothike)
            .OrderBy(x => x.Seira)
            .ToList();

        return staseis.Select(x =>
        {
            var katagrafi = x.Katagrafi!;
            var paraggelia = katagrafi.Paraggelia;

            int synolikaTemaxia =
                paraggelia?.Xalia.Sum(h => h.Posotita) ?? 0;

            int fylaxi =
                paraggelia?.Xalia
                    .Where(h => h.SeFylaxi)
                    .Sum(h => h.Posotita) ?? 0;

            string kodikosKaiXalia =
                katagrafi.TyposKatagrafis ==
                TyposKatagrafis.Paralavi
                    ? "ΠΑΡΑΛΑΒΗ"
                    : $"{paraggelia?.KodikosXalion} " +
                      $"Π{synolikaTemaxia}" +
                      (fylaxi > 0
                          ? $" Φ{fylaxi}"
                          : string.Empty);

            return new DromologioStasiListItem
            {
                DromologioStasiId =
                    x.DromologioStasiId,

                KatagrafiId =
                    x.KatagrafiId,

                Seira =
                    x.Seira,

                Ora =
                    x.Ora,

                KodikosKaiXalia =
                    kodikosKaiXalia.Trim(),

                Pelatis =
                    katagrafi.Pelatis?.Onomateponymo
                    ?? string.Empty,

                Tilefono =
                    katagrafi.Pelatis?.Tilefono1
                    ?? string.Empty,

                Perioxi =
                    katagrafi.EnallaktikiPerioxi
                    ?? katagrafi.Pelatis?.Perioxi
                    ?? string.Empty,

                Diefthinsi =
                    katagrafi.EnallaktikiDiefthinsi
                    ?? katagrafi.Pelatis?.Diefthinsi
                    ?? string.Empty,

          

                Sxolio =
                    x.SxolioDromologiou
                    ?? string.Empty
            };
        }).ToList();
    }



    public void AddKatagrafesToDate(
      DateOnly imerominia,
      IEnumerable<int> katagrafiIds)
    {
        using var db = DbContextFactory.Create();
        using var transaction = db.Database.BeginTransaction();

        try
        {
            var ids = katagrafiIds
                .Distinct()
                .ToList();

            if (ids.Count == 0)
                return;

            var dromologio = db.Dromologia
                .FirstOrDefault(x =>
                    x.Imerominia == imerominia);

            if (dromologio == null)
            {
                dromologio = new Dromologio
                {
                    Imerominia = imerominia,
                    OraEnarxis = new TimeOnly(8, 0),
                    DiastimaLepton = 15,
                    CreatedAt = DateTime.Now
                };

                db.Dromologia.Add(dromologio);
                db.SaveChanges();
            }

            int nextSeira = db.DromologioStaseis
                .Where(x =>
                    x.DromologioId ==
                    dromologio.DromologioId &&
                    !x.Oloklirothike)
                .Select(x => (int?)x.Seira)
                .Max() ?? 0;

            foreach (int katagrafiId in ids)
            {
                var katagrafi = db.Katagrafes
                    .FirstOrDefault(x =>
                        x.KatagrafiId == katagrafiId);

                if (katagrafi == null)
                    continue;

                var existingStop = db.DromologioStaseis
                    .FirstOrDefault(x =>
                        x.KatagrafiId == katagrafiId &&
                        !x.Oloklirothike);

                /*
                 * Αν υπάρχει ήδη σε άλλη ημέρα,
                 * τη μεταφέρουμε στη νέα.
                 */
                if (existingStop != null)
                {
                    if (existingStop.DromologioId !=
                        dromologio.DromologioId)
                    {
                        nextSeira++;

                        existingStop.DromologioId =
                            dromologio.DromologioId;

                        existingStop.Seira = nextSeira;

                        existingStop.Ora =
                            dromologio.OraEnarxis.AddMinutes(
                                (nextSeira - 1) *
                                dromologio.DiastimaLepton);
                    }
                }
                else
                {
                    nextSeira++;

                    db.DromologioStaseis.Add(
                        new DromologioStasi
                        {
                            DromologioId =
                                dromologio.DromologioId,

                            KatagrafiId =
                                katagrafiId,

                            Seira = nextSeira,

                            Ora =
                                dromologio.OraEnarxis.AddMinutes(
                                    (nextSeira - 1) *
                                    dromologio.DiastimaLepton),

                            Oloklirothike = false,
                            CreatedAt = DateTime.Now
                        });
                }

                katagrafi.Katastasi =
                    KatastasiKatagrafis.SeDromologio;
            }

            db.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void MoveStopToDate(
        int dromologioStasiId,
        DateOnly neaImerominia)
    {
        using var db = DbContextFactory.Create();

        var stop = db.DromologioStaseis
            .FirstOrDefault(x =>
                x.DromologioStasiId == dromologioStasiId);

        if (stop == null)
            return;

        var newRoute = db.Dromologia
            .FirstOrDefault(x =>
                x.Imerominia == neaImerominia);

        if (newRoute == null)
        {
            newRoute = new Dromologio
            {
                Imerominia = neaImerominia,
                OraEnarxis = new TimeOnly(8, 0),
                DiastimaLepton = 15,
                CreatedAt = DateTime.Now
            };

            db.Dromologia.Add(newRoute);
            db.SaveChanges();
        }

        int nextSeira = db.DromologioStaseis
            .Where(x => x.DromologioId == newRoute.DromologioId)
            .Select(x => (int?)x.Seira)
            .Max() ?? 0;

        stop.DromologioId = newRoute.DromologioId;
        stop.Seira = nextSeira + 1;
        stop.Ora = newRoute.OraEnarxis
            .AddMinutes(
                nextSeira *
                newRoute.DiastimaLepton);

        db.SaveChanges();
    }
    public void CompleteStop(
    int dromologioStasiId,
    decimal? posoPouEispraktike,
    string? sxolioOloklirosis)
    {
        using var db = DbContextFactory.Create();
        using var transaction = db.Database.BeginTransaction();

        try
        {
            var stop = db.DromologioStaseis
                .Include(x => x.Katagrafi)
                .FirstOrDefault(x =>
                    x.DromologioStasiId == dromologioStasiId);

            if (stop == null)
            {
                throw new InvalidOperationException(
                    "Η στάση δεν βρέθηκε.");
            }

            if (stop.Oloklirothike)
                return;

            DateTime now = DateTime.Now;

            stop.Oloklirothike = true;
            stop.ImerominiaOloklirosis = now;
            stop.PosoPouEispraktike = posoPouEispraktike;
            stop.SxolioOloklirosis =
                string.IsNullOrWhiteSpace(sxolioOloklirosis)
                    ? null
                    : sxolioOloklirosis.Trim();

            if (stop.Katagrafi != null)
            {
                stop.Katagrafi.Katastasi =
                    KatastasiKatagrafis.Olokliromeni;

                stop.Katagrafi.ImerominiaOloklirosis = now;
                stop.Katagrafi.SxolioOloklirosis =
                    stop.SxolioOloklirosis;

                if (posoPouEispraktike.HasValue &&
                    posoPouEispraktike.Value > 0 &&
                    stop.Katagrafi.ParaggeliaId.HasValue)
                {
                    db.Pliromes.Add(new Pliromi
                    {
                        ParaggeliaId =
                            stop.Katagrafi.ParaggeliaId.Value,

                        Poso = posoPouEispraktike.Value,
                        ImerominiaPliromis = now,
                        TroposPliromis = "Μετρητά",
                        Paratiriseis =
                            $"Είσπραξη από δρομολόγιο #{stop.DromologioStasiId}"
                    });
                }
            }

            db.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
    public void UpdateStopOrder(
        int dromologioStasiId,
        int seira,
        TimeOnly? ora)
    {
        using var db = DbContextFactory.Create();

        var stop = db.DromologioStaseis
            .FirstOrDefault(x =>
                x.DromologioStasiId == dromologioStasiId);

        if (stop == null)
            return;

        stop.Seira = seira;
        stop.Ora = ora;

        db.SaveChanges();
    }
}