using LibraryManagementSystem.Models.ViewModels;

namespace LibraryManagementSystem.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardViewModel> GetDashboardDataAsync();
}
