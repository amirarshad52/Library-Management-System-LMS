using DAL.DB;
using Microsoft.EntityFrameworkCore;
namespace DAL.Queries;
public class EmailNotificationQueries(LmsDbContext db)
{
 public async Task<List<EmailNotification>> GetPendingAsync(CancellationToken cancellationToken) => await db.EmailNotifications
            .Where(x => x.Status == "Pending")
            .OrderBy(x => x.CreatedAt)
            .Take(10)
            .ToListAsync(cancellationToken);
 public Task<int> SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
