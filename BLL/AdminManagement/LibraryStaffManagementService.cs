
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.AdminManagement
{
    public sealed class LibraryStaffManagementService : ILibraryStaffManagementService
    {
        private readonly LmsDbContext _db;

        public LibraryStaffManagementService(LmsDbContext db)
        {
            _db = db;
        }

        private async Task<int> GetManagerLibraryId(int managerUserId)
        {
            var libraryQuery =
                from profile in _db.AdminProfiles.AsNoTracking()
                where profile.UserId == managerUserId
                    && profile.LibraryId != null
                select profile.LibraryId;

            var libraryId = await libraryQuery.SingleOrDefaultAsync();

            if (!libraryId.HasValue)
                throw new UnauthorizedAccessException(
                    "Library Manager is not assigned to a library.");

            return libraryId.Value;
        }

        public async Task<StaffManagementViewModel> GetLibraryStaffAsync(
            int managerUserId)
        {
            int libraryId = await GetManagerLibraryId(managerUserId);

            var staffQuery =
                from profile in _db.StaffProfiles.AsNoTracking()
                join account in _db.UserAccounts.AsNoTracking()
                    on profile.UserId equals account.UserId
                join library in _db.Libraries.AsNoTracking()
                    on profile.LibraryId equals library.LibraryId
                where profile.LibraryId == libraryId
                    && account.Role == "Staff"
                orderby account.FullName
                select new StaffListItemViewModel
                {
                    UserId = account.UserId,
                    StaffId = profile.StaffId,
                    LibraryId = profile.LibraryId,
                    FullName = account.FullName,
                    Email = account.Email,
                    LibraryName = library.LibraryName,
                    IsActive = account.IsActive,
                    CreatedAt = account.CreatedAt
                };

            var staff = await staffQuery.ToListAsync();

            return new StaffManagementViewModel
            {
                TotalStaff = staff.Count,
                ActiveStaff = staff.Count(x => x.IsActive),
                InactiveStaff = staff.Count(x => !x.IsActive),
                StaffMembers = staff
            };
        }

        public async Task<bool> SetLibraryStaffStatusAsync(
            int managerUserId,
            int targetUserId,
            bool isActive)
        {
            // Verify the Library Manager's assigned library.
            int libraryId = await GetManagerLibraryId(managerUserId);

            // Find only Staff belonging to this Library Manager's library.
            var accountQuery =
                from profile in _db.StaffProfiles
                join user in _db.UserAccounts
                    on profile.UserId equals user.UserId
                where profile.LibraryId == libraryId
                    && profile.UserId == targetUserId
                    && user.Role == "Staff"
                select user;

            var account = await accountQuery.SingleOrDefaultAsync();

            if (account == null)
                return false;

            // No database update needed if status is already correct.
            if (account.IsActive == isActive)
                return true;

            bool oldStatus = account.IsActive;

            // Update Staff account status.
            account.IsActive = isActive;

            // Record the action using values allowed by CK_AuditLogs_Action.
            _db.UserAccountAuditLogs.Add(new UserAccountAuditLog
            {
                TargetUserId = targetUserId,
                PerformedByUserId = managerUserId,

                Action = isActive
                    ? "StaffActivated"
                    : "StaffDeactivated",

                OldRole = "Staff",
                NewRole = "Staff",

                OldIsActive = oldStatus,
                NewIsActive = isActive,

                ChangedAt = DateTime.UtcNow
            });

            // Save account status and audit record together.
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
