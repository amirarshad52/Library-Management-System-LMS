
using Model.ViewModels;

namespace BLL.Dashboard
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetSystemAdminDashboardAsync();

        Task<DashboardViewModel> GetLibraryManagerDashboardAsync(
            int adminUserId);

        Task<DashboardViewModel> GetStaffDashboardAsync(
            int staffUserId);

        Task<DashboardViewModel> GetStudentDashboardAsync(
            int studentUserId);
    }
}
