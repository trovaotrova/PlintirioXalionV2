using Microsoft.EntityFrameworkCore;
using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Enums;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Context;

namespace PlintirioXalionV2.Data.Repositories;

public class ParaggeliaRepository : IParaggeliaRepository
{
    public List<EkkremisMetrisiItem> GetPendingMeasurements()
    {
        using var db = DbContextFactory.Create();

        return db.Paraggelies
            .AsNoTracking()
            .Include(p => p.Pelatis)
            .Where(p =>
                p.Katastasi ==
                KatastasiParaggelias.AnamoniMetrisis)
            .OrderByDescending(p => p.ImerominiaParalavis)
            .Select(p => new EkkremisMetrisiItem
            {
                ParaggeliaId = p.ParaggeliaId,
                PelatisId = p.PelatisId,
                KodikosXalion = p.KodikosXalion,
                Pelatis = p.Pelatis != null
                    ? p.Pelatis.Onomateponymo
                    : string.Empty,
                Tilefono = p.Pelatis != null
                    ? p.Pelatis.Tilefono1
                    : string.Empty,
                Perioxi = p.Pelatis != null
                    ? p.Pelatis.Perioxi ?? string.Empty
                    : string.Empty,
                DilomenaTemaxia = p.DilomenaTemaxia,
                ProorizetaiGiaFylaxi =
                    p.ProorizetaiGiaFylaxi,
                ImerominiaParalavis =
                    p.ImerominiaParalavis
            })
            .ToList();
    }

    public void CompleteMeasurement(
     int paraggeliaId,
     IEnumerable<XaliMeasurementInput> xalia)
    {
        using var db = DbContextFactory.Create();
        using var transaction = db.Database.BeginTransaction();

        try
        {
            var paraggelia = db.Paraggelies
                .Include(p => p.Xalia)
                .FirstOrDefault(p =>
                    p.ParaggeliaId == paraggeliaId);

            if (paraggelia == null)
            {
                throw new InvalidOperationException(
                    "Η παραγγελία δεν βρέθηκε.");
            }

            var completedRows = xalia
                .Where(x =>
                    x.Platos > 0 &&

                    x.Mikos > 0 &&
                    x.TimiAnaTm >= 0)
                .ToList();

            if (completedRows.Count >
                paraggelia.DilomenaTemaxia)
            {
                throw new InvalidOperationException(
                    "Οι μετρήσεις είναι περισσότερες από τα δηλωμένα τεμάχια.");
            }

            /*
             * Κρατάμε μόνο τις γραμμές που έχουν πραγματικά
             * συμπληρωθεί. Οι κενές γραμμές δεν αποθηκεύονται.
             *
             * Όταν ανοίξει ξανά το παράθυρο, θα φορτώσουμε
             * τις αποθηκευμένες και θα προσθέσουμε κενές μέχρι
             * να φτάσουμε τα δηλωμένα τεμάχια.
             */
            db.Xalia.RemoveRange(paraggelia.Xalia);

            foreach (var grammi in completedRows)
            {
                paraggelia.Xalia.Add(new Xali
                {
                    Posotita = 1,
                    Platos = grammi.Platos,
                    TyposTemaxiou = grammi.TyposTemaxiou,
                    Mikos = grammi.Mikos,
                    TimiAnaTm = grammi.TimiAnaTm,

                    SeFylaxi =
                        paraggelia.ProorizetaiGiaFylaxi,

                    TimiFylaxisAnaTm =
                        paraggelia.ProorizetaiGiaFylaxi
                            ? grammi.TimiFylaxisAnaTm
                            : 0,

                    Perigrafi =
                        CleanOptional(grammi.Perigrafi),

                    Paratiriseis =
                        CleanOptional(grammi.Paratiriseis)
                });
            }

            bool oloklirothike =
                completedRows.Count ==
                paraggelia.DilomenaTemaxia;

            if (!oloklirothike)
            {
                paraggelia.Katastasi =
                    KatastasiParaggelias.AnamoniMetrisis;
            }
            else
            {
                paraggelia.Katastasi =
                    paraggelia.ProorizetaiGiaFylaxi
                        ? KatastasiParaggelias.SeFylaxi
                        : KatastasiParaggelias.SeEpexergasia;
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

    private static string? CleanOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
    public int AddInitialReceipt(Paraggelia paraggelia)
    {
        using var db = DbContextFactory.Create();

        paraggelia.Katastasi =
            KatastasiParaggelias.AnamoniMetrisis;

        paraggelia.CreatedAt = DateTime.Now;

        db.Paraggelies.Add(paraggelia);
        db.SaveChanges();

        return paraggelia.ParaggeliaId;
    }
    public List<EnergiParaggeliaItem> GetActiveByPelatis(
        int pelatisId)
    {
        using var db = DbContextFactory.Create();

        var paraggelies = db.Paraggelies
            .AsNoTracking()
            .Include(p => p.Xalia)
            .Include(p => p.Pliromes)
            .Where(p =>
                p.PelatisId == pelatisId &&
                p.Katastasi != KatastasiParaggelias.Paradothike)
            .ToList();

        return paraggelies
            .Select(p =>
            {
                decimal synoloXalion = p.Xalia.Sum(x =>
                {
                    decimal tetragonika =
                        x.Posotita * x.Platos * x.Mikos;

                    decimal plisi =
                        tetragonika * x.TimiAnaTm;

                    decimal fylaxi = x.SeFylaxi
                        ? tetragonika * x.TimiFylaxisAnaTm
                        : 0;

                    return plisi + fylaxi;
                });

                return new EnergiParaggeliaItem
                {
                    ParaggeliaId = p.ParaggeliaId,
                    PelatisId = p.PelatisId,
                    KodikosXalion = p.KodikosXalion,

                    SynolikaTemaxia =
                        p.Xalia.Sum(x => x.Posotita),

                    TemaxiaSeFylaxi =
                        p.Xalia
                            .Where(x => x.SeFylaxi)
                            .Sum(x => x.Posotita),

                    SynolikaTetragonika =
                        p.Xalia.Sum(x =>
                            x.Posotita *
                            x.Platos *
                            x.Mikos),

                    SynolikoPoso =
                        Math.Max(0, synoloXalion - p.Ekptosi),

                    Pliromeno =
                        p.Pliromes.Sum(x => x.Poso)
                };
            })
            .OrderByDescending(p => p.ParaggeliaId)
            .ToList();
    }


    public ParaggeliaDetailsModel? GetDetails(
    int paraggeliaId)
    {
        using var db = DbContextFactory.Create();

        var paraggelia = db.Paraggelies
            .AsNoTracking()
            .Include(p => p.Pelatis)
            .Include(p => p.Xalia)
            .Include(p => p.Pliromes)
            .FirstOrDefault(p =>
                p.ParaggeliaId == paraggeliaId);

        if (paraggelia == null)
            return null;

        int arithmos = 0;

        var xalia = paraggelia.Xalia
            .OrderBy(x => x.XaliId)
            .Select(x =>
            {
                arithmos++;

                decimal tetragonika =
                    x.Posotita * x.Platos * x.Mikos;

                decimal posoPlisimatos =
                    tetragonika * x.TimiAnaTm;

                decimal posoFylaxis =
                    x.SeFylaxi
                        ? tetragonika * x.TimiFylaxisAnaTm
                        : 0;

                return new ParaggeliaXaliDetailsItem
                {
                    XaliId = x.XaliId,
                    Arithmos = arithmos,
                    Perigrafi = x.Perigrafi ?? string.Empty,
                    Platos = x.Platos,
                    Mikos = x.Mikos,
                    Tetragonika = tetragonika,
                    TimiAnaTm = x.TimiAnaTm,
                    SeFylaxi = x.SeFylaxi,
                    TimiFylaxisAnaTm = x.TimiFylaxisAnaTm,
                    PosoPlisimatos = posoPlisimatos,
                    PosoFylaxis = posoFylaxis,
                    Paratiriseis =
                        x.Paratiriseis ?? string.Empty
                };
            })
            .ToList();

        return new ParaggeliaDetailsModel
        {
            ParaggeliaId = paraggelia.ParaggeliaId,
            KodikosXalion = paraggelia.KodikosXalion,
            Pelatis =
                paraggelia.Pelatis?.Onomateponymo
                ?? string.Empty,
            ImerominiaParalavis =
                paraggelia.ImerominiaParalavis,
            Katastasi = paraggelia.Katastasi,
            Ekptosi = paraggelia.Ekptosi,
            Pliromeno =
                paraggelia.Pliromes.Sum(x => x.Poso),
            Paratiriseis =
                paraggelia.Paratiriseis ?? string.Empty,
            Xalia = xalia
        };
    }

    public List<XaliMeasurementInput> GetSavedMeasurements(
    int paraggeliaId)
    {
        using var db = DbContextFactory.Create();

        return db.Xalia
            .AsNoTracking()
            .Where(x => x.ParaggeliaId == paraggeliaId)
            .OrderBy(x => x.XaliId)
            .Select(x => new XaliMeasurementInput
            {
                XaliId = x.XaliId,
                TyposTemaxiou = x.TyposTemaxiou,
                Platos = x.Platos,
                Mikos = x.Mikos,
                TimiAnaTm = x.TimiAnaTm,
                TimiFylaxisAnaTm = x.TimiFylaxisAnaTm,
                Perigrafi = x.Perigrafi,
                Paratiriseis = x.Paratiriseis
            })
            .ToList();
    }
    public void AddPayment(Pliromi pliromi)
    {
        using var db = DbContextFactory.Create();

        bool paraggeliaExists = db.Paraggelies
            .Any(p =>
                p.ParaggeliaId == pliromi.ParaggeliaId);

        if (!paraggeliaExists)
        {
            throw new InvalidOperationException(
                "Η παραγγελία δεν βρέθηκε.");
        }

        if (pliromi.Poso <= 0)
        {
            throw new InvalidOperationException(
                "Το ποσό πληρωμής πρέπει να είναι μεγαλύτερο από μηδέν.");
        }

        db.Pliromes.Add(pliromi);
        db.SaveChanges();
    }
}