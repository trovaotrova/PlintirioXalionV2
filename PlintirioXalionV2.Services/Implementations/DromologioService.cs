using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Repositories;
using PlintirioXalionV2.Services.Interfaces;

namespace PlintirioXalionV2.Services.Implementations;

public class DromologioService : IDromologioService
{
    private readonly IDromologioRepository _repository;

    public DromologioService(
        IDromologioRepository repository)
    {
        _repository = repository;
    }

    public Dromologio GetOrCreateByDate(
        DateOnly imerominia)
    {
        return _repository.GetOrCreateByDate(imerominia);
    }

    public List<DromologioStasiListItem> GetStopsByDate(
        DateOnly imerominia)
    {
        return _repository.GetStopsByDate(imerominia);
    }

    public void AddKatagrafesToDate(
        DateOnly imerominia,
        IEnumerable<int> katagrafiIds)
    {
        _repository.AddKatagrafesToDate(
            imerominia,
            katagrafiIds);
    }

    public void MoveStopToDate(
        int dromologioStasiId,
        DateOnly neaImerominia)
    {
        _repository.MoveStopToDate(
            dromologioStasiId,
            neaImerominia);
    }

    public void UpdateStopOrder(
        int dromologioStasiId,
        int seira,
        TimeOnly? ora)
    {
        _repository.UpdateStopOrder(
            dromologioStasiId,
            seira,
            ora);
    }

    public void CompleteStop(
    int dromologioStasiId,
    decimal? posoPouEispraktike,
    string? sxolioOloklirosis)
    {
        _repository.CompleteStop(
            dromologioStasiId,
            posoPouEispraktike,
            sxolioOloklirosis);
    }
}