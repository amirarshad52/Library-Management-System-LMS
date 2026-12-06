using Model.ViewModels;

namespace BLL.StudentPortal
{
    public interface IStudentPortalService
    {
        Task<StudentDashboardViewModel?> GetDashboardAsync(int userId);

        Task<List<StudentLoanItemViewModel>?> GetLoansAsync(
            int userId,
            bool activeOnly);
    }
}