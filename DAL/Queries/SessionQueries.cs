using DAL.DB;
using Microsoft.EntityFrameworkCore;
namespace DAL.Queries;
public class SessionQueries(LmsDbContext db)
{
 public async Task<UserAccount?> GetAccountAsync(int userId) => await db.UserAccounts
                            .AsNoTracking()
                            .SingleOrDefaultAsync(
                                x => x.UserId == userId);
 public async Task<int> GetSessionVersionAsync(int userId) => await db.UserAccountAuditLogs
                                    .Where(x => x.TargetUserId == userId)
                                    .Select(x => (int?)x.AuditId)
                                    .MaxAsync() ?? 0;
 public async Task<int?> GetStaffProfilesLibraryIdAsync(int userId) => await db.StaffProfiles
                                        .AsNoTracking()
                                        .Where(x => x.UserId == userId)
                                        .Select(x => (int?)x.LibraryId)
                                        .SingleOrDefaultAsync();
 public async Task<int?> GetAdminProfilesLibraryIdAsync(int userId) => await db.AdminProfiles
                                        .AsNoTracking()
                                        .Where(x => x.UserId == userId)
                                        .Select(x => x.LibraryId)
                                        .SingleOrDefaultAsync();
}
