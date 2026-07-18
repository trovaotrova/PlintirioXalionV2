using Microsoft.EntityFrameworkCore;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Enums;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Context;

namespace PlintirioXalionV2.Data.Repositories;

public class KatagrafiRepository : IKatagrafiRepository
{
    public List<KatagrafiListItem> GetActiveForList()
    {
        using var db = DbContextFactory.Create();

        var katagrafes = db.Katagrafes
            .AsNoTracking()
            .Include(x => x.Pelatis)
            .Include(x => x.Paraggelia)
                .ThenInclude(x => x!.Xalia)
            .Where(x =>
                x.Katastasi == KatastasiKatagrafis.Ekkremis ||
                x.Katastasi == KatastasiKatagrafis.SeDromologio)
            .OrderByDescending(x => x.ImerominiaKlisis)
            .ToList();

        return katagrafes
            .Select(x =>
            {
                int synolikaTemaxia =
                    x.Paraggelia?.Xalia.Sum(h => h.Posotita) ?? 0;

                int temaxiaSeFylaxi =
                    x.Paraggelia?.Xalia
                        .Where(h => h.SeFylaxi)
                        .Sum(h => h.Posotita) ?? 0;

                string provoliXalion = synolikaTemaxia > 0
                    ? $"Π{synolikaTemaxia}"
                    : string.Empty;

                if (temaxiaSeFylaxi > 0)
                {
                    provoliXalion += $" Φ{temaxiaSeFylaxi}";
                }

                return new KatagrafiListItem
                {
                    KatagrafiId = x.KatagrafiId,
                    PelatisId = x.PelatisId,
                    ParaggeliaId = x.ParaggeliaId,

                    Pelatis =
                        x.Pelatis?.Onomateponymo ?? string.Empty,

                    Tilefono =
                        x.Pelatis?.Tilefono1 ?? string.Empty,

                    Perioxi =
                        x.EnallaktikiPerioxi
                        ?? x.Pelatis?.Perioxi
                        ?? string.Empty,

                    TyposKatagrafis = x.TyposKatagrafis,
                    Katastasi = x.Katastasi,
                    ImerominiaKlisis = x.ImerominiaKlisis,
                    ZitoumeniImerominia = x.ZitoumeniImerominia,
                    ZitoumeniOra = x.ZitoumeniOra,
                    Sxolio = x.Sxolio ?? string.Empty,

                    KodikosXalion =
                        x.Paraggelia?.KodikosXalion
                        ?? string.Empty,

                    ProvoliXalion = provoliXalion,

                    TheleiApodeixi = x.TheleiApodeixi
                };
            })
            .ToList();
    }

    public List<KatagrafiHistoryItem> GetHistory(
    DateTime? apo,
    DateTime? eos)
    {
        using var db = DbContextFactory.Create();

        var query = db.Katagrafes
            .AsNoTracking()
            .Include(x => x.Pelatis)
            .Include(x => x.Paraggelia)
                .ThenInclude(x => x!.Xalia)
            .Include(x => x.Staseis)
            .Where(x =>
                x.Katastasi == KatastasiKatagrafis.Olokliromeni ||
                x.Katastasi == KatastasiKatagrafis.Akyromeni);

        if (apo.HasValue)
        {
            DateTime start = apo.Value.Date;

            query = query.Where(x =>
                x.ImerominiaOloklirosis >= start);
        }

        if (eos.HasValue)
        {
            DateTime endExclusive =
                eos.Value.Date.AddDays(1);

            query = query.Where(x =>
                x.ImerominiaOloklirosis < endExclusive);
        }

        var items = query
            .OrderByDescending(x => x.ImerominiaOloklirosis)
            .ToList();

        return items.Select(x =>
        {
            int synolikaTemaxia =
                x.Paraggelia?.Xalia.Sum(h => h.Posotita) ?? 0;

            int temaxiaSeFylaxi =
                x.Paraggelia?.Xalia
                    .Where(h => h.SeFylaxi)
                    .Sum(h => h.Posotita) ?? 0;

            string kodikosKaiXalia =
                x.TyposKatagrafis == TyposKatagrafis.Paralavi
                    ? "ΠΑΡΑΛΑΒΗ"
                    : $"{x.Paraggelia?.KodikosXalion} " +
                      $"Π{synolikaTemaxia}" +
                      (temaxiaSeFylaxi > 0
                          ? $" Φ{temaxiaSeFylaxi}"
                          : string.Empty);

            var lastStop = x.Staseis
                .OrderByDescending(s => s.ImerominiaOloklirosis)
                .FirstOrDefault();

            return new KatagrafiHistoryItem
            {
                KatagrafiId = x.KatagrafiId,
                Pelatis =
                    x.Pelatis?.Onomateponymo ?? string.Empty,
                Tilefono =
                    x.Pelatis?.Tilefono1 ?? string.Empty,
                KodikosKaiXalia = kodikosKaiXalia.Trim(),
                TyposKatagrafis = x.TyposKatagrafis,
                Katastasi = x.Katastasi,
                ImerominiaKlisis = x.ImerominiaKlisis,
                ImerominiaOloklirosis = x.ImerominiaOloklirosis,
                Sxolio = x.Sxolio ?? string.Empty,
                SxolioOloklirosis =
                    x.SxolioOloklirosis ?? string.Empty,
                PosoPouEispraktike =
                    lastStop?.PosoPouEispraktike
            };
        }).ToList();
    }
    public Katagrafi? GetById(int katagrafiId)
    {
        using var db = DbContextFactory.Create();

        return db.Katagrafes
            .AsNoTracking()
            .Include(x => x.Pelatis)
            .Include(x => x.Paraggelia)
                .ThenInclude(x => x!.Xalia)
            .Include(x => x.Paraggelia)
                .ThenInclude(x => x!.Pliromes)
            .FirstOrDefault(x =>
                x.KatagrafiId == katagrafiId);
    }

    public int Add(Katagrafi katagrafi)
    {
        using var db = DbContextFactory.Create();

        db.Katagrafes.Add(katagrafi);
        db.SaveChanges();

        return katagrafi.KatagrafiId;
    }
    public void DeleteHistory(
    IEnumerable<int> katagrafiIds)
    {
        using var db = DbContextFactory.Create();
        using var transaction = db.Database.BeginTransaction();

        try
        {
            var ids = katagrafiIds
                .Distinct()
                .ToList();

            var katagrafes = db.Katagrafes
                .Include(x => x.Staseis)
                .Where(x =>
                    ids.Contains(x.KatagrafiId) &&
                    (
                        x.Katastasi == KatastasiKatagrafis.Olokliromeni ||
                        x.Katastasi == KatastasiKatagrafis.Akyromeni
                    ))
                .ToList();

            foreach (var katagrafi in katagrafes)
            {
                db.DromologioStaseis.RemoveRange(
                    katagrafi.Staseis);
            }

            db.Katagrafes.RemoveRange(katagrafes);

            db.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Update(Katagrafi katagrafi)
    {
        using var db = DbContextFactory.Create();

        var existing = db.Katagrafes
            .FirstOrDefault(x =>
                x.KatagrafiId == katagrafi.KatagrafiId);

        if (existing == null)
        {
            throw new InvalidOperationException(
                "Η καταχώρηση δεν βρέθηκε.");
        }

        existing.PelatisId = katagrafi.PelatisId;
        existing.ParaggeliaId = katagrafi.ParaggeliaId;
        existing.TyposKatagrafis = katagrafi.TyposKatagrafis;
        existing.ZitoumeniImerominia =
            katagrafi.ZitoumeniImerominia;
        existing.ZitoumeniOra = katagrafi.ZitoumeniOra;
        existing.EnallaktikiPerioxi =
            katagrafi.EnallaktikiPerioxi;
        existing.EnallaktikiDiefthinsi =
            katagrafi.EnallaktikiDiefthinsi;
        existing.TheleiApodeixi = katagrafi.TheleiApodeixi;
        existing.Sxolio = katagrafi.Sxolio;

        db.SaveChanges();
    }

    public void Cancel(int katagrafiId)
    {
        using var db = DbContextFactory.Create();

        var katagrafi = db.Katagrafes
            .FirstOrDefault(x =>
                x.KatagrafiId == katagrafiId);

        if (katagrafi == null)
            return;

        katagrafi.Katastasi =
            KatastasiKatagrafis.Akyromeni;

        katagrafi.ImerominiaOloklirosis =
            DateTime.Now;

        db.SaveChanges();
    }
}