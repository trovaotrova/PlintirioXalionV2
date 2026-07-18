using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;

namespace PlintirioXalionV2.Data.Repositories;

public interface IParaggeliaRepository
{
    List<XaliMeasurementInput> GetSavedMeasurements(
    int paraggeliaId);
    ParaggeliaDetailsModel? GetDetails(int paraggeliaId);
    List<EnergiParaggeliaItem> GetActiveByPelatis(
        int pelatisId);

    List<EkkremisMetrisiItem> GetPendingMeasurements();

    int AddInitialReceipt(Paraggelia paraggelia);

    void CompleteMeasurement(
        int paraggeliaId,
        IEnumerable<XaliMeasurementInput> xalia);

    void AddPayment(Pliromi pliromi);
}