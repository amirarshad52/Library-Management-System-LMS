using Model.ViewModels;

namespace BLL.Loans
{
    public interface ILoanService
    {
        Task<LoanIndexViewModel> GetLoansAsync(
            int userId,
            bool isStaff);

        Task<IssueBookPageViewModel> GetIssuePageAsync(
            int userId,
            bool isStaff,
            string? search,
            int? studentId);

        Task<int> CreateProvisionalStudentAsync(
            int userId,
            bool isStaff,
            string fullName,
            string universityEmail);

        Task IssueAsync(
            int userId,
            bool isStaff,
            IssueLoanViewModel model);

        Task<ReturnBookPageViewModel> GetReturnPageAsync(
            int userId,
            bool isStaff,
            string? search,
            int? studentId);

        Task<bool> ReturnAsync(
            int userId,
            bool isStaff,
            int loanId);
    }
}