
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.AdminManagement
{
    public class StaffManagementService
    {
        private readonly StaffManagementQueries _queries;
        public StaffManagementService(LmsDbContext db)
        {
            _queries = new StaffManagementQueries(db);
        }

        public Task<StaffManagementViewModel> GetStaffManagementAsync()
            => _queries.GetStaffManagementAsync();

        public Task CreateStaffAsync(
            int performedByUserId,
            CreateStaffViewModel model)
            => _queries.CreateStaffAsync(performedByUserId, model);

        public Task<bool> SetStaffStatusAsync(
            int performedByUserId,
            int targetUserId,
            bool isActive)
            => _queries.SetStaffStatusAsync(performedByUserId, targetUserId, isActive);

        public Task<bool> TransferStaffAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason)
            => _queries.TransferStaffAsync(performedByUserId, targetUserId, newLibraryId, reason);

        public Task<bool> PromoteStaffToLibraryManagerAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason)
            => _queries.PromoteStaffToLibraryManagerAsync(performedByUserId, targetUserId, newLibraryId, reason);

        public Task<bool> DemoteLibraryManagerToStaffAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason)
            => _queries.DemoteLibraryManagerToStaffAsync(performedByUserId, targetUserId, newLibraryId, reason);
    }
}
