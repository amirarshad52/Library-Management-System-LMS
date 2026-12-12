
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.Dashboard
{
    public class DashboardService
    {
        private readonly DashboardQueries _queries;
        public DashboardService(LmsDbContext context)
        {
            _queries = new DashboardQueries(context);
        }

        public Task<DashboardViewModel> GetSystemAdminDashboardAsync()
            => _queries.GetSystemAdminDashboardAsync();

        public Task<DashboardViewModel> GetLibraryManagerDashboardAsync(int adminUserId)
            => _queries.GetLibraryManagerDashboardAsync(adminUserId);

        public Task<DashboardViewModel> GetStaffDashboardAsync(int staffUserId)
            => _queries.GetStaffDashboardAsync(staffUserId);

        public Task<DashboardViewModel> GetStudentDashboardAsync(int studentUserId)
            => _queries.GetStudentDashboardAsync(studentUserId);
    }
}
