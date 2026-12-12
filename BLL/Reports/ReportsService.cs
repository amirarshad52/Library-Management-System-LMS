using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.Reports
{
    public class ReportsService
    {
        private readonly ReportsQueries _queries;
        public ReportsService(LmsDbContext db)
        {
            _queries = new ReportsQueries(db);
        }

        public Task<ReportsViewModel> GetSystemReportsAsync()
            => _queries.GetSystemReportsAsync();

        public Task<ReportsViewModel> GetLibraryReportsAsync(
            int managerUserId)
            => _queries.GetLibraryReportsAsync(managerUserId);
    }
}
