using PlintirioXalionV2.Core.Entities;
using PlintirioXalionV2.Core.Models;

namespace PlintirioXalionV2.Services.Interfaces;

public interface IPelatisService
{
    PelatisDetailsModel? GetDetails(int pelatisId);
    List<Pelatis> GetAllActive();

    Pelatis? GetById(int pelatisId);

    int Add(Pelatis pelatis);

    void Update(Pelatis pelatis);

    void Deactivate(int pelatisId);
    PelatisHistoryModel? GetHistory(int pelatisId);
}