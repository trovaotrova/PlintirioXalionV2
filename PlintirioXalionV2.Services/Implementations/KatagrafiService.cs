using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Repositories;
using PlintirioXalionV2.Services.Interfaces;

namespace PlintirioXalionV2.Services.Implementations;

public class KatagrafiService : IKatagrafiService
{
    private readonly IKatagrafiRepository _repository;

    public KatagrafiService(
        IKatagrafiRepository repository)
    {
        _repository = repository;
    }
    public List<KatagrafiHistoryItem> GetHistory(
    DateTime? apo,
    DateTime? eos)
    {
        return _repository.GetHistory(apo, eos);
    }

    public void DeleteHistory(
        IEnumerable<int> katagrafiIds)
    {
        _repository.DeleteHistory(katagrafiIds);
    }

    public List<KatagrafiListItem> GetActiveForList()
    {
        return _repository.GetActiveForList();
    }
    public Katagrafi? GetById(int katagrafiId)
    {
        return _repository.GetById(katagrafiId);
    }

    public int Add(Katagrafi katagrafi)
    {
        return _repository.Add(katagrafi);
    }

    public void Update(Katagrafi katagrafi)
    {
        _repository.Update(katagrafi);
    }

    public void Cancel(int katagrafiId)
    {
        _repository.Cancel(katagrafiId);
    }
}