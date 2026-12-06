
using Model.ViewModels;

namespace BLL.AdminManagement
{
    public interface IAdminManagementService
    {
        Task<AdminManagementIndexViewModel>
            GetLibraryManagerManagementAsync();

        Task<LibraryManagementViewModel>
            GetLibrariesAsync();

        Task CreateLibraryAsync(
            int performedByUserId,
            CreateLibraryViewModel model);

        Task CreateLibraryManagerAsync(
            int performedByUserId,
            CreateLibraryManagerViewModel model);

        Task<bool> SetLibraryManagerStatusAsync(
            int performedByUserId,
            int targetUserId,
            bool isActive);

        Task<bool> TransferLibraryManagerAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason);
    }
}
