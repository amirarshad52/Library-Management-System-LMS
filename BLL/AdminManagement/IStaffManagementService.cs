using Model.ViewModels;

namespace BLL.AdminManagement
{
    public interface IStaffManagementService
    {
        Task<StaffManagementViewModel> GetStaffManagementAsync();

        Task CreateStaffAsync(
            int performedByUserId,
            CreateStaffViewModel model);

        Task<bool> SetStaffStatusAsync(
            int performedByUserId,
            int targetUserId,
            bool isActive);

        Task<bool> TransferStaffAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason);

        Task<bool> PromoteStaffToLibraryManagerAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason);

        Task<bool> DemoteLibraryManagerToStaffAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason);
    }
}