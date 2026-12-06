
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.AdminManagement
{
    public class AdminManagementService : IAdminManagementService
    {
        private readonly LmsDbContext _context;

        public AdminManagementService(LmsDbContext context)
        {
            _context = context;
        }

        public async Task<AdminManagementIndexViewModel>
            GetLibraryManagerManagementAsync()
        {
            var managerQuery =
                from managerAccount in _context.UserAccounts.AsNoTracking()
                join profile in _context.AdminProfiles.AsNoTracking()
                    on managerAccount.UserId equals profile.UserId
                where managerAccount.Role == "LibraryManager"
                orderby profile.LibraryId, managerAccount.FullName
                select new LibraryManagerListItemViewModel
                {
                    UserId = managerAccount.UserId,
                    AdminId = profile.AdminId,
                    LibraryId = profile.LibraryId,

                    LibraryName =
                        (from library in _context.Libraries.AsNoTracking()
                         where library.LibraryId == profile.LibraryId
                         select library.LibraryName)
                        .FirstOrDefault() ?? "Not assigned",

                    FullName = managerAccount.FullName,
                    Email = managerAccount.Email,
                    IsActive = managerAccount.IsActive,
                    CreatedAt = managerAccount.CreatedAt
                };

            var managers = await managerQuery.ToListAsync();

            var librariesQuery =
                from library in _context.Libraries.AsNoTracking()
                orderby library.LibraryName
                select new LibraryOptionViewModel
                {
                    LibraryId = library.LibraryId,
                    LibraryName = library.LibraryName
                };

            var libraries = await librariesQuery.ToListAsync();

            var activeManagersQuery =
                from manager in managers
                where manager.IsActive
                select manager;

            var inactiveManagersQuery =
                from manager in managers
                where !manager.IsActive
                select manager;

            return new AdminManagementIndexViewModel
            {
                TotalLibraryManagers = managers.Count,
                ActiveLibraryManagers = activeManagersQuery.Count(),
                InactiveLibraryManagers = inactiveManagersQuery.Count(),
                LibraryManagers = managers,
                Libraries = libraries
            };
        }

        public async Task<LibraryManagementViewModel> GetLibrariesAsync()
        {
            var librariesQuery =
                from library in _context.Libraries.AsNoTracking()
                orderby library.LibraryName
                select new LibraryOptionViewModel
                {
                    LibraryId = library.LibraryId,
                    LibraryName = library.LibraryName
                };

            return new LibraryManagementViewModel
            {
                Libraries = await librariesQuery.ToListAsync()
            };
        }

        public async Task CreateLibraryAsync(
            int performedByUserId,
            CreateLibraryViewModel model)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            string name = model.LibraryName.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidOperationException(
                    "Library name is required.");
            }

            var existingLibraryQuery =
                from library in _context.Libraries
                where library.LibraryName == name
                select library;

            bool exists = await existingLibraryQuery.AnyAsync();

            if (exists)
            {
                throw new InvalidOperationException(
                    "A library with this name already exists.");
            }

            _context.Libraries.Add(new Library
            {
                LibraryName = name,
                Location = string.IsNullOrWhiteSpace(model.Location)
                    ? null
                    : model.Location.Trim()
            });

            await _context.SaveChangesAsync();
        }

        public async Task CreateLibraryManagerAsync(
            int performedByUserId,
            CreateLibraryManagerViewModel model)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            string email = model.Email.Trim().ToLowerInvariant();
            string fullName = model.FullName.Trim();

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(fullName) ||
                model.LibraryId <= 0)
            {
                throw new InvalidOperationException(
                    "Name, email and library are required.");
            }

            var libraryQuery =
                from library in _context.Libraries
                where library.LibraryId == model.LibraryId
                select library;

            bool libraryExists = await libraryQuery.AnyAsync();

            if (!libraryExists)
            {
                throw new InvalidOperationException(
                    "Selected library was not found.");
            }

            var emailQuery =
                from existingAccount in _context.UserAccounts
                where existingAccount.Email == email
                select existingAccount;

            bool emailExists = await emailQuery.AnyAsync();

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "An account with this email already exists.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var newAccount = new UserAccount
            {
                Email = email,
                FullName = fullName,
                Role = "LibraryManager",
                IsActive = true,
                IsMainAdmin = false
            };

            newAccount.AdminProfile = new AdminProfile
            {
                LibraryId = model.LibraryId
            };

            _context.UserAccounts.Add(newAccount);

            await _context.SaveChangesAsync();

            _context.UserAccountAuditLogs.Add(new UserAccountAuditLog
            {
                TargetUserId = newAccount.UserId,
                PerformedByUserId = performedByUserId,
                Action = "LibraryManagerCreated",
                OldRole = null,
                NewRole = "LibraryManager",
                OldIsActive = null,
                NewIsActive = true
            });

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }

        public async Task<bool> SetLibraryManagerStatusAsync(
            int performedByUserId,
            int targetUserId,
            bool isActive)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            var targetQuery =
                from targetAccount in _context.UserAccounts
                where targetAccount.UserId == targetUserId
                    && targetAccount.Role == "LibraryManager"
                    && !targetAccount.IsMainAdmin
                select targetAccount;

            var targetAccountRecord =
                await targetQuery.FirstOrDefaultAsync();

            if (targetAccountRecord == null)
                return false;

            if (targetAccountRecord.IsActive == isActive)
                return true;

            bool oldStatus = targetAccountRecord.IsActive;

            targetAccountRecord.IsActive = isActive;

            _context.UserAccountAuditLogs.Add(new UserAccountAuditLog
            {
                TargetUserId = targetAccountRecord.UserId,
                PerformedByUserId = performedByUserId,
                Action = isActive
                    ? "LibraryManagerActivated"
                    : "LibraryManagerDeactivated",
                OldRole = "LibraryManager",
                NewRole = "LibraryManager",
                OldIsActive = oldStatus,
                NewIsActive = isActive
            });

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> TransferLibraryManagerAsync(
            int performedByUserId,
            int targetUserId,
            int newLibraryId,
            string? reason)
        {
            await EnsureSystemAdminAsync(performedByUserId);

            var libraryQuery =
                from library in _context.Libraries
                where library.LibraryId == newLibraryId
                select library;

            bool libraryExists = await libraryQuery.AnyAsync();

            if (!libraryExists)
            {
                throw new InvalidOperationException(
                    "Selected library was not found.");
            }

            var targetQuery =
                from targetAccount in _context.UserAccounts
                join profile in _context.AdminProfiles
                    on targetAccount.UserId equals profile.UserId
                where targetAccount.UserId == targetUserId
                    && targetAccount.Role == "LibraryManager"
                select new
                {
                    Account = targetAccount,
                    Profile = profile
                };

            var target = await targetQuery.FirstOrDefaultAsync();

            if (target == null)
                return false;

            if (target.Profile.LibraryId == newLibraryId)
                return true;

            int? oldLibraryId = target.Profile.LibraryId;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            target.Profile.LibraryId = newLibraryId;

            _context.UserLibraryTransferLogs.Add(
                new UserLibraryTransferLog
                {
                    TargetUserId = targetUserId,
                    OldLibraryId = oldLibraryId,
                    NewLibraryId = newLibraryId,
                    PerformedByUserId = performedByUserId,
                    Reason = string.IsNullOrWhiteSpace(reason)
                        ? null
                        : reason.Trim()
                });

            _context.UserAccountAuditLogs.Add(
                new UserAccountAuditLog
                {
                    TargetUserId = targetUserId,
                    PerformedByUserId = performedByUserId,
                    Action = "UserTransferred",
                    OldRole = "LibraryManager",
                    NewRole = "LibraryManager"
                });

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }

        private async Task EnsureSystemAdminAsync(int userId)
        {
            var adminQuery =
                from adminAccount in _context.UserAccounts
                where adminAccount.UserId == userId
                    && adminAccount.Role == "Admin"
                    && adminAccount.IsMainAdmin
                    && adminAccount.IsActive
                select adminAccount;

            bool allowed = await adminQuery.AnyAsync();

            if (!allowed)
            {
                throw new UnauthorizedAccessException(
                    "Only the active system Admin can perform this action.");
            }
        }
    }
}
