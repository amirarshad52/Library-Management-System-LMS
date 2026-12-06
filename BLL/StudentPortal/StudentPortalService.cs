
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.StudentPortal
{
    public sealed class StudentPortalService : IStudentPortalService
    {
        private readonly LmsDbContext _db;

        public StudentPortalService(LmsDbContext db)
        {
            _db = db;
        }

        public async Task<StudentDashboardViewModel?> GetDashboardAsync(
            int userId)
        {
            // Get student profile
            var studentQuery =
                from profile in _db.StudentProfiles.AsNoTracking()
                where profile.UserId == userId
                select profile;

            var student = await studentQuery.SingleOrDefaultAsync();

            if (student == null)
                return null;

            var today = DateOnly.FromDateTime(DateTime.Today);

            // Get student's loans
            var loansQuery =
                from loan in _db.Loans.AsNoTracking()
                where loan.StudentId == student.StudentId
                select loan;

            // Recent loans
            var recentLoansQuery =
                from loan in loansQuery
                orderby loan.IssueDate descending
                select new StudentLoanItemViewModel
                {
                    LoanId = loan.LoanId,
                    BookTitle = loan.Copy.Book.Title,
                    CopyCode = loan.Copy.CopyCode,
                    LibraryName = loan.Copy.Library.LibraryName,
                    IssueDate = loan.IssueDate,
                    DueDate = loan.DueDate,
                    ReturnDate = loan.ReturnDate,
                    Status = loan.ReturnDate != null
                        ? "Returned"
                        : (loan.DueDate < today ? "Overdue" : "Issued")
                };

            var recentLoans = await recentLoansQuery
                .Take(8)
                .ToListAsync();

            // Active loans count
            var activeLoansQuery =
                from loan in loansQuery
                where loan.ReturnDate == null
                select loan;

            var activeLoans = await activeLoansQuery.CountAsync();

            // Overdue loans count
            var overdueLoansQuery =
                from loan in loansQuery
                where loan.ReturnDate == null
                    && loan.DueDate < today
                select loan;

            var overdueLoans = await overdueLoansQuery.CountAsync();

            // Total loans count
            var totalLoansQuery =
                from loan in loansQuery
                select loan;

            var totalLoans = await totalLoansQuery.CountAsync();

            return new StudentDashboardViewModel
            {
                StudentName = student.StudentName,
                ActiveLoans = activeLoans,
                OverdueLoans = overdueLoans,
                TotalLoans = totalLoans,
                RecentLoans = recentLoans
            };
        }

        public async Task<List<StudentLoanItemViewModel>?> GetLoansAsync(
            int userId,
            bool activeOnly)
        {
            // Find student ID
            var studentIdQuery =
                from profile in _db.StudentProfiles.AsNoTracking()
                where profile.UserId == userId
                select (int?)profile.StudentId;

            var studentId = await studentIdQuery.SingleOrDefaultAsync();

            if (!studentId.HasValue)
                return null;

            // Get student's loans
            var loansQuery =
                from loan in _db.Loans.AsNoTracking()
                where loan.StudentId == studentId.Value
                select loan;

            // Filter active loans when requested
            var filteredLoansQuery =
                from loan in loansQuery
                where !activeOnly || loan.ReturnDate == null
                select loan;

            var today = DateOnly.FromDateTime(DateTime.Today);

            // Project loan information
            var resultQuery =
                from loan in filteredLoansQuery
                orderby loan.IssueDate descending
                select new StudentLoanItemViewModel
                {
                    LoanId = loan.LoanId,
                    BookTitle = loan.Copy.Book.Title,
                    CopyCode = loan.Copy.CopyCode,
                    LibraryName = loan.Copy.Library.LibraryName,
                    IssueDate = loan.IssueDate,
                    DueDate = loan.DueDate,
                    ReturnDate = loan.ReturnDate,
                    Status = loan.ReturnDate != null
                        ? "Returned"
                        : (loan.DueDate < today ? "Overdue" : "Issued")
                };

            return await resultQuery.ToListAsync();
        }
    }
}
