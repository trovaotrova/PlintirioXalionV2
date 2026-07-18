using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Repositories;
using PlintirioXalionV2.Services.Interfaces;

namespace PlintirioXalionV2.Services.Implementations;

public class PelatisService : IPelatisService
{
    private readonly IPelatisRepository _repository;

    public PelatisService(IPelatisRepository repository)
    {
        _repository = repository;
    }
    public PelatisHistoryModel? GetHistory(int pelatisId)
    {
        return _repository.GetHistory(pelatisId);
    }

    public List<Pelatis> GetAllActive()
    {
        return _repository.GetAllActive();
    }
    public PelatisDetailsModel? GetDetails(int pelatisId)
    {
        return _repository.GetDetails(pelatisId);
    }

    public Pelatis? GetById(int pelatisId)
    {
        return _repository.GetById(pelatisId);
    }

    public int Add(Pelatis pelatis)
    {
        return _repository.Add(pelatis);
    }

    public void Update(Pelatis pelatis)
    {
        _repository.Update(pelatis);
    }

    public void Deactivate(int pelatisId)
    {
        _repository.Deactivate(pelatisId);
    }
}