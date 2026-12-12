
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.StudentPortal
{
    public class StudentPortalService
    {
        private readonly StudentPortalQueries _queries;
        public StudentPortalService(LmsDbContext db)
        {
            _queries = new StudentPortalQueries(db);
        }

        public Task<StudentDashboardViewModel?> GetDashboardAsync(
            int userId)
            => _queries.GetDashboardAsync(userId);

        public Task<List<StudentLoanItemViewModel>?> GetLoansAsync(
            int userId,
            bool activeOnly)
            => _queries.GetLoansAsync(userId, activeOnly);
    }
}
