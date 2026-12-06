
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.AdminManagement
{
    public class StaffManagementService : IStaffManagementService
    {
        private readonly LmsDbContext _db;

        public StaffManagementService(LmsDbContext db)
        {
            _db = db;
        }

        private async Task EnsureSystemAdminAsync(int userId)
        {
            var isAdmin = await (
                from user in _db.UserAccounts
                where user.UserId == userId
                    && user.Role == "Admin"
                    && user.IsMainAdmin
                    && user.IsActive
                select user.UserId
            ).AnyAsync();

            if (!isAdmin)
                throw new UnauthorizedAccessException(
                    "Only the active system Admin can manage Staff and Library Managers.");
        }

        private async Task<bool> LibraryExistsAsync(int libraryId)
        {
            return await (
                from library in _db.Libraries
                where library.LibraryId == libraryId
                select library.LibraryId
            ).AnyAsync();
        }

        private async Task SaveTransferHistoryAsync(
            int performedByUserId,
            int targetUserId,
            int? oldLibraryId,
            int newLibraryId,
            string action)
        {
            _db.UserLibraryTransferLogs.Add(
                new UserLibraryTransferLog
                {
                    TargetUserId = targetUserId,
                    OldLibraryId = oldLibraryId,
                    NewLibraryId = newLibraryId,
                    PerformedByUserId = performedByUserId,
                    Reason = action,
                    TransferredAt = DateTime.UtcNow
                });
        }

        public async Task<StaffManagementViewModel> GetStaffManagementAsync()
        {
            var staffQuery =
                from staff in _db.StaffProfiles
                join user in _db.UserAccounts
                    on staff.UserId equals user.UserId
                join library in _db.Libraries
                    on staff.LibraryId equals library.LibraryId
                where user.Role == "Staff"
                orderby user.CreatedAt descending
                select new StaffListItemViewModel
                {
                    UserId = user.UserId,
                    StaffId = staff.StaffId,
                    LibraryId = staff.LibraryId,
                    FullName = user.FullName,
                    Email = user.Email,
                    LibraryName = library.LibraryName,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt
                };

            var librariesQuery =
                from library in _db.Libraries
                orderby library.LibraryName
                select new StaffLibraryOptionViewModel
                {
                    LibraryId = library.LibraryId,
                    LibraryName = library.LibraryName
                };

            var staffMembers = await staffQuery.ToListAsync();
            var libraries = await librariesQuery.ToListAsync();

            var activeStaffQuery =
                from staff in staffMembers
                where staff.IsActive
                select staff;

            var inactiveStaffQuery =
                from staff in staffMembers
                where !staff.IsActive
                select staff;

            return new StaffManagementViewModel
            {
                TotalStaff = staffMembers.Count,
                ActiveStaff = activeStaffQuery.Count(),
                InactiveStaff = inactiveStaffQuery.Count(),
                StaffMembers = staffMembers,
                Libraries = libraries
            };
        }

        public async Task CreateStaffAsync(
            int performedByUserId,
            CreateStaffViewModel model)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            var email = model.Email.Trim().ToLowerInvariant();

            var existingEmail = await (
                from user in _db.UserAccounts
                where user.Email.ToLower() == email
                select user.UserId
            ).AnyAsync();

            if (existingEmail)
                throw new InvalidOperationException(
                    "This email address is already registered.");

            if (!await LibraryExistsAsync(model.LibraryId))
                throw new InvalidOperationException(
                    "The selected library does not exist.");

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            try
            {
                var user = new UserAccount
                {
                    Email = email,
                    FullName = model.FullName.Trim(),
                    Role = "Staff",
                    IsActive = true,
                    IsMainAdmin = false,
                    GoogleSubject = null,
                    CreatedAt = DateTime.UtcNow
                };

                _db.UserAccounts.Add(user);

                await _db.SaveChangesAsync();

                _db.StaffProfiles.Add(new StaffProfile
                {
                    UserId = user.UserId,
                    LibraryId = model.LibraryId
                });

                _db.UserAccountAuditLogs.Add(
                    new UserAccountAuditLog
                    {
                        TargetUserId = user.UserId,
                        PerformedByUserId = performedByUserId,
                        Action = "StaffCreated",
                        OldRole = null,
                        NewRole = "Staff",
                        OldIsActive = null,
                        NewIsActive = true,
                        ChangedAt = DateTime.UtcNow
                    });

                await _db.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> SetStaffStatusAsync(
            int performedByUserId,
            int targetUserId,
            bool isActive)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            var staffUserQuery =
                from user in _db.UserAccounts
                join staff in _db.StaffProfiles
                    on user.UserId equals staff.UserId
                where user.UserId == targetUserId
                    && user.Role == "Staff"
                select user;

            var staffUser = await staffUserQuery.FirstOrDefaultAsync();

            if (staffUser == null)
                return false;

            if (staffUser.IsActive == isActive)
                return true;

            var oldStatus = staffUser.IsActive;

            staffUser.IsActive = isActive;

            _db.UserAccountAuditLogs.Add(
                new UserAccountAuditLog
                {
                    TargetUserId = targetUserId,
                    PerformedByUserId = performedByUserId,
                    Action = isActive
                        ? "StaffActivated"
                        : "StaffDeactivated",
                    OldRole = "Staff",
                    NewRole = "Staff",
                    OldIsActive = oldStatus,
                    NewIsActive = isActive,
                    ChangedAt = DateTime.UtcNow
                });

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> TransferStaffAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            var staffProfileQuery =
                from staff in _db.StaffProfiles
                join user in _db.UserAccounts
                    on staff.UserId equals user.UserId
                where user.UserId == targetUserId
                    && user.Role == "Staff"
                select staff;

            var staffProfile =
                await staffProfileQuery.FirstOrDefaultAsync();

            if (staffProfile == null)
                return false;

            if (!await LibraryExistsAsync(newLibraryId))
                throw new InvalidOperationException(
                    "The selected library does not exist.");

            if (staffProfile.LibraryId == newLibraryId)
                throw new InvalidOperationException(
                    "Staff member is already assigned to this library.");

            var oldLibraryId = staffProfile.LibraryId;

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            try
            {
                staffProfile.LibraryId = newLibraryId;

                _db.UserLibraryTransferLogs.Add(
                    new UserLibraryTransferLog
                    {
                        TargetUserId = targetUserId,
                        OldLibraryId = oldLibraryId,
                        NewLibraryId = newLibraryId,
                        PerformedByUserId = performedByUserId,
                        Reason = string.IsNullOrWhiteSpace(reason)
                            ? "Staff library transfer"
                            : reason.Trim(),
                        TransferredAt = DateTime.UtcNow
                    });

                _db.UserAccountAuditLogs.Add(
                    new UserAccountAuditLog
                    {
                        TargetUserId = targetUserId,
                        PerformedByUserId = performedByUserId,
                        Action = "UserTransferred",
                        OldRole = "Staff",
                        NewRole = "Staff",
                        ChangedAt = DateTime.UtcNow
                    });

                await _db.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> PromoteStaffToLibraryManagerAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            if (!await LibraryExistsAsync(newLibraryId))
                throw new InvalidOperationException(
                    "The selected library does not exist.");

            var staffDataQuery =
                from user in _db.UserAccounts
                join staff in _db.StaffProfiles
                    on user.UserId equals staff.UserId
                where user.UserId == targetUserId
                    && user.Role == "Staff"
                select new
                {
                    User = user,
                    Staff = staff
                };

            var staffData =
                await staffDataQuery.FirstOrDefaultAsync();

            if (staffData == null)
                return false;

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            try
            {
                var oldLibraryId = staffData.Staff.LibraryId;

                var adminProfileQuery =
                    from profile in _db.AdminProfiles
                    where profile.UserId == targetUserId
                    select profile;

                var adminProfile =
                    await adminProfileQuery.FirstOrDefaultAsync();

                if (adminProfile == null)
                {
                    adminProfile = new AdminProfile
                    {
                        UserId = targetUserId,
                        LibraryId = newLibraryId
                    };

                    _db.AdminProfiles.Add(adminProfile);
                }
                else
                {
                    adminProfile.LibraryId = newLibraryId;
                }

                staffData.User.Role = "LibraryManager";

                await SaveTransferHistoryAsync(
                    performedByUserId,
                    targetUserId,
                    oldLibraryId,
                    newLibraryId,
                    string.IsNullOrWhiteSpace(reason)
                        ? "Staff promoted to Library Manager"
                        : reason.Trim());

                _db.UserAccountAuditLogs.Add(
                    new UserAccountAuditLog
                    {
                        TargetUserId = targetUserId,
                        PerformedByUserId = performedByUserId,
                        Action = "RoleChanged",
                        OldRole = "Staff",
                        NewRole = "LibraryManager",
                        OldIsActive = staffData.User.IsActive,
                        NewIsActive = staffData.User.IsActive,
                        ChangedAt = DateTime.UtcNow
                    });

                await _db.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DemoteLibraryManagerToStaffAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            if (!await LibraryExistsAsync(newLibraryId))
                throw new InvalidOperationException(
                    "The selected library does not exist.");

            var managerDataQuery =
                from user in _db.UserAccounts
                join profile in _db.AdminProfiles
                    on user.UserId equals profile.UserId
                where user.UserId == targetUserId
                    && user.Role == "LibraryManager"
                    && !user.IsMainAdmin
                select new
                {
                    User = user,
                    Profile = profile
                };

            var managerData =
                await managerDataQuery.FirstOrDefaultAsync();

            if (managerData == null)
                return false;

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            try
            {
                var oldLibraryId = managerData.Profile.LibraryId;

                var staffProfileQuery =
                    from profile in _db.StaffProfiles
                    where profile.UserId == targetUserId
                    select profile;

                var staffProfile =
                    await staffProfileQuery.FirstOrDefaultAsync();

                if (staffProfile == null)
                {
                    staffProfile = new StaffProfile
                    {
                        UserId = targetUserId,
                        LibraryId = newLibraryId
                    };

                    _db.StaffProfiles.Add(staffProfile);
                }
                else
                {
                    staffProfile.LibraryId = newLibraryId;
                }

                managerData.User.Role = "Staff";

                await SaveTransferHistoryAsync(
                    performedByUserId,
                    targetUserId,
                    oldLibraryId,
                    newLibraryId,
                    string.IsNullOrWhiteSpace(reason)
                        ? "Library Manager transferred to Staff"
                        : reason.Trim());

                _db.UserAccountAuditLogs.Add(
                    new UserAccountAuditLog
                    {
                        TargetUserId = targetUserId,
                        PerformedByUserId = performedByUserId,
                        Action = "RoleChanged",
                        OldRole = "LibraryManager",
                        NewRole = "Staff",
                        OldIsActive = managerData.User.IsActive,
                        NewIsActive = managerData.User.IsActive,
                        ChangedAt = DateTime.UtcNow
                    });

                await _db.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
