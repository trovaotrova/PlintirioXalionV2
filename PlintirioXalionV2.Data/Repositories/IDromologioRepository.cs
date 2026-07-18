using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;

namespace PlintirioXalionV2.Data.Repositories;

public interface IDromologioRepository
{
    Dromologio GetOrCreateByDate(DateOnly imerominia);

    List<DromologioStasiListItem> GetStopsByDate(
        DateOnly imerominia);

    void AddKatagrafesToDate(
        DateOnly imerominia,
        IEnumerable<int> katagrafiIds);

    void MoveStopToDate(
        int dromologioStasiId,
        DateOnly neaImerominia);

    void UpdateStopOrder(
        int dromologioStasiId,
        int seira,
        TimeOnly? ora);

    void CompleteStop(
    int dromologioStasiId,
    decimal? posoPouEispraktike,
    string? sxolioOloklirosis);
}