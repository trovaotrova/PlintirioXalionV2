using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;

namespace PlintirioXalionV2.Data.Repositories;

public interface IKatagrafiRepository
{
    List<KatagrafiHistoryItem> GetHistory(
    DateTime? apo,
    DateTime? eos);

    void DeleteHistory(IEnumerable<int> katagrafiIds);
    List<KatagrafiListItem> GetActiveForList();

    Katagrafi? GetById(int katagrafiId);

    int Add(Katagrafi katagrafi);

    void Update(Katagrafi katagrafi);

    void Cancel(int katagrafiId);
}