using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Repositories;
using PlintirioXalionV2.Services.Interfaces;

namespace PlintirioXalionV2.Services.Implementations;

public class ParaggeliaService : IParaggeliaService
{
    private readonly IParaggeliaRepository _repository;

    public ParaggeliaService(
        IParaggeliaRepository repository)
    {
        _repository = repository;
    }

    public List<EnergiParaggeliaItem> GetActiveByPelatis(
        int pelatisId)
    {
        return _repository.GetActiveByPelatis(pelatisId);
    }
    public List<EkkremisMetrisiItem> GetPendingMeasurements()
    {
        return _repository.GetPendingMeasurements();
    }

    public int AddInitialReceipt(Paraggelia paraggelia)
    {
        return _repository.AddInitialReceipt(paraggelia);
    }
    public void CompleteMeasurement(
    int paraggeliaId,
    IEnumerable<XaliMeasurementInput> xalia)
    {
        _repository.CompleteMeasurement(
            paraggeliaId,
            xalia);
    }

    public List<XaliMeasurementInput> GetSavedMeasurements(
    int paraggeliaId)
    {
        return _repository.GetSavedMeasurements(paraggeliaId);
    }
    public void AddPayment(Pliromi pliromi)
    {
        _repository.AddPayment(pliromi);
    }
    public ParaggeliaDetailsModel? GetDetails(
    int paraggeliaId)
    {
        return _repository.GetDetails(paraggeliaId);
    }
}