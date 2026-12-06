
using Model.ViewModels;

namespace BLL.Reports
{
    public interface IReportsService
    {
        Task<ReportsViewModel> GetSystemReportsAsync();

        Task<ReportsViewModel> GetLibraryReportsAsync(int managerUserId);
    }
}
