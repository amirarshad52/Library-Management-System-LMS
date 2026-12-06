using Model.ViewModels;

namespace BLL.AdminManagement
{
    public interface ILibraryStaffManagementService
    {
        Task<StaffManagementViewModel> GetLibraryStaffAsync(int managerUserId);
        Task<bool> SetLibraryStaffStatusAsync(int managerUserId, int targetUserId, bool isActive);
    }
}
