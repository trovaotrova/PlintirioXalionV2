using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;

namespace PlintirioXalionV2.Data.Repositories;

public interface IPelatisRepository
{
    List<Pelatis> GetAllActive();

    Pelatis? GetById(int pelatisId);

    PelatisDetailsModel? GetDetails(int pelatisId);

    PelatisHistoryModel? GetHistory(int pelatisId);

    int Add(Pelatis pelatis);

    void Update(Pelatis pelatis);

    void Deactivate(int pelatisId);
}