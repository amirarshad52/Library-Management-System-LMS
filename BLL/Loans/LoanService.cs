using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.Loans
{
    public class LoanService
    {
        private readonly LoanQueries _queries;
        public LoanService(LmsDbContext db)
        {
            _queries = new LoanQueries(db);
        }

        public Task<LoanIndexViewModel> GetLoansAsync(
            int userId,
            bool isStaff)
            => _queries.GetLoansAsync(userId, isStaff);

        public Task<IssueBookPageViewModel> GetIssuePageAsync(
            int userId,
            bool isStaff,
            string? search,
            int? studentId)
            => _queries.GetIssuePageAsync(userId, isStaff, search, studentId);

        public Task<int> CreateProvisionalStudentAsync(
            int userId,
            bool isStaff,
            string fullName,
            string universityEmail)
            => _queries.CreateProvisionalStudentAsync(userId, isStaff, fullName, universityEmail);

        public Task IssueAsync(
            int userId,
            bool isStaff,
            IssueLoanViewModel model)
            => _queries.IssueAsync(userId, isStaff, model);

        public Task<ReturnBookPageViewModel> GetReturnPageAsync(
            int userId,
            bool isStaff,
            string? search,
            int? studentId)
            => _queries.GetReturnPageAsync(userId, isStaff, search, studentId);

        public Task<bool> ReturnAsync(
            int userId,
            bool isStaff,
            int loanId)
            => _queries.ReturnAsync(userId, isStaff, loanId);
    }
}
