using PlintirioXalionV2.Core.Models;
using PlintirioXalionV2.Data.Repositories;
using PlintirioXalionV2.Services.Interfaces;

namespace PlintirioXalionV2.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _repository;

    public DashboardService(
        IDashboardRepository repository)
    {
        _repository = repository;
    }

    public DashboardModel GetDashboard()
    {
        return _repository.GetDashboard();
    }
}