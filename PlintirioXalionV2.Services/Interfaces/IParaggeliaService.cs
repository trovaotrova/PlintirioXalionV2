using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;

namespace PlintirioXalionV2.Services.Interfaces;

public interface IParaggeliaService
{
    List<EkkremisMetrisiItem> GetPendingMeasurements();
    List<XaliMeasurementInput> GetSavedMeasurements(
    int paraggeliaId);
    int AddInitialReceipt(Paraggelia paraggelia);
    List<EnergiParaggeliaItem> GetActiveByPelatis(
        int pelatisId);
    void CompleteMeasurement(
    int paraggeliaId,
    IEnumerable<XaliMeasurementInput> xalia);
    void AddPayment(Pliromi pliromi);
    ParaggeliaDetailsModel? GetDetails(int paraggeliaId);
}