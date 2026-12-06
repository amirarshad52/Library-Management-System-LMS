
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace BLL.Authentication
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly LmsDbContext _context;
        private readonly string _bootstrapMainAdminEmail;
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(
            LmsDbContext context,
            IConfiguration configuration,
            ILogger<AuthenticationService> logger)
        {
            _context = context;
            _logger = logger;

            _bootstrapMainAdminEmail =
                configuration["Authentication:BootstrapMainAdminEmail"]
                ?.Trim()
                .ToLowerInvariant() ?? string.Empty;
        }

        public async Task<ClaimsPrincipal?> AuthenticateGoogleUserAsync(
            ClaimsPrincipal googlePrincipal)
        {
            var subject = googlePrincipal.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            var email = googlePrincipal.FindFirst(
                ClaimTypes.Email)?.Value?.Trim().ToLowerInvariant();

            var fullName = googlePrincipal.FindFirst(
                ClaimTypes.Name)?.Value?.Trim();

            var verified = googlePrincipal.FindFirst(
                "google_email_verified")?.Value;

            _logger.LogWarning(
                "Google claims diagnostic: SubjectPresent={SubjectPresent}, " +
                "EmailPresent={EmailPresent}, NamePresent={NamePresent}, " +
                "VerifiedClaim={VerifiedClaim}, BootstrapEmailConfigured={BootstrapConfigured}",
                !string.IsNullOrWhiteSpace(subject),
                !string.IsNullOrWhiteSpace(email),
                !string.IsNullOrWhiteSpace(fullName),
                verified ?? "MISSING",
                !string.IsNullOrWhiteSpace(_bootstrapMainAdminEmail));

            if (string.IsNullOrWhiteSpace(subject) ||
                string.IsNullOrWhiteSpace(email) ||
                !string.Equals(
                    verified,
                    "true",
                    StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    "Google authentication rejected: Required identity claim missing or email not verified.");

                return null;
            }

            var emailParts = email.Split('@');

            if (emailParts.Length != 2 ||
                string.IsNullOrWhiteSpace(emailParts[0]) ||
                string.IsNullOrWhiteSpace(emailParts[1]))
            {
                _logger.LogWarning(
                    "Google authentication rejected: Invalid email structure.");

                return null;
            }

            var domain = emailParts[1];

            bool isUolEmail =
                domain.Equals(
                    "uol.edu.pk",
                    StringComparison.OrdinalIgnoreCase)
                ||
                domain.EndsWith(
                    ".uol.edu.pk",
                    StringComparison.OrdinalIgnoreCase);

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var userBySubjectQuery =
                    from account in _context.UserAccounts
                        .Include(u => u.StudentProfile)
                        .Include(u => u.StaffProfile)
                        .Include(u => u.AdminProfile)
                    where account.GoogleSubject == subject
                    select account;

                var user = await userBySubjectQuery.SingleOrDefaultAsync();

                if (user == null)
                {
                    var userByEmailQuery =
                        from account in _context.UserAccounts
                            .Include(u => u.StudentProfile)
                            .Include(u => u.StaffProfile)
                            .Include(u => u.AdminProfile)
                        where account.Email == email
                        select account;

                    user = await userByEmailQuery.SingleOrDefaultAsync();
                }

                if (user != null)
                {
                    if (!string.Equals(
                        user.Email,
                        email,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        _logger.LogWarning(
                            "Authentication rejected: Account email mismatch.");

                        await transaction.RollbackAsync();
                        return null;
                    }

                    if (!string.IsNullOrWhiteSpace(user.GoogleSubject) &&
                        user.GoogleSubject != subject)
                    {
                        _logger.LogWarning(
                            "Authentication rejected: Google identity mismatch.");

                        await transaction.RollbackAsync();
                        return null;
                    }

                    if (!user.IsActive)
                    {
                        _logger.LogWarning(
                            "Authentication rejected: Account inactive.");

                        await transaction.RollbackAsync();
                        return null;
                    }

                    if (user.IsMainAdmin && user.Role != "Admin")
                    {
                        _logger.LogWarning(
                            "Authentication rejected: Invalid Main Admin role.");

                        await transaction.RollbackAsync();
                        return null;
                    }

                    if (user.Role == "Student")
                    {
                        if (!isUolEmail)
                        {
                            _logger.LogWarning(
                                "Authentication rejected: Student email is outside UOL domain.");

                            await transaction.RollbackAsync();
                            return null;
                        }

                        var linkedProfileQuery =
                            from student in _context.StudentProfiles
                            where student.UserId == user.UserId
                            select student;

                        var linkedProfile =
                            await linkedProfileQuery.SingleOrDefaultAsync();

                        var emailProfileQuery =
                            from student in _context.StudentProfiles
                            where student.UniversityEmail == email
                            select student;

                        var emailProfile =
                            await emailProfileQuery.SingleOrDefaultAsync();

                        if (linkedProfile != null &&
                            !string.Equals(
                                linkedProfile.UniversityEmail,
                                email,
                                StringComparison.OrdinalIgnoreCase))
                        {
                            _logger.LogWarning(
                                "Authentication rejected: Student profile email mismatch.");

                            await transaction.RollbackAsync();
                            return null;
                        }

                        if (emailProfile != null &&
                            emailProfile.UserId != null &&
                            emailProfile.UserId != user.UserId)
                        {
                            _logger.LogWarning(
                                "Authentication rejected: Student profile belongs to another account.");

                            await transaction.RollbackAsync();
                            return null;
                        }

                        if (linkedProfile == null)
                        {
                            if (emailProfile == null)
                            {
                                _logger.LogWarning(
                                    "Authentication rejected: Student profile missing.");

                                await transaction.RollbackAsync();
                                return null;
                            }

                            emailProfile.UserId = user.UserId;
                        }
                        else if (emailProfile != null &&
                                 emailProfile.StudentId != linkedProfile.StudentId)
                        {
                            _logger.LogWarning(
                                "Authentication rejected: Conflicting student profiles.");

                            await transaction.RollbackAsync();
                            return null;
                        }
                    }
                    else if (user.Role == "Staff")
                    {
                        if (user.StaffProfile == null)
                        {
                            _logger.LogWarning(
                                "Authentication rejected: Staff profile missing.");

                            await transaction.RollbackAsync();
                            return null;
                        }
                    }
                    else if (user.Role == "Admin")
                    {
                        if (user.AdminProfile == null || !user.IsMainAdmin)
                        {
                            _logger.LogWarning(
                                "Authentication rejected: System Admin profile or flag is invalid.");

                            await transaction.RollbackAsync();
                            return null;
                        }
                    }
                    else if (user.Role == "LibraryManager")
                    {
                        if (user.AdminProfile == null ||
                            !user.AdminProfile.LibraryId.HasValue)
                        {
                            _logger.LogWarning(
                                "Authentication rejected: Library Manager profile or library assignment missing.");

                            await transaction.RollbackAsync();
                            return null;
                        }
                    }
                    else
                    {
                        _logger.LogWarning(
                            "Authentication rejected: Unsupported database role.");

                        await transaction.RollbackAsync();
                        return null;
                    }

                    if (string.IsNullOrWhiteSpace(user.GoogleSubject))
                    {
                        user.GoogleSubject = subject;
                    }
                }
                else
                {
                    bool isBootstrapMainAdmin =
                        !string.IsNullOrWhiteSpace(_bootstrapMainAdminEmail)
                        &&
                        string.Equals(
                            email,
                            _bootstrapMainAdminEmail,
                            StringComparison.OrdinalIgnoreCase);

                    if (isBootstrapMainAdmin)
                    {
                        if (string.IsNullOrWhiteSpace(fullName))
                        {
                            _logger.LogWarning(
                                "Main Admin provisioning rejected: Google name missing.");

                            await transaction.RollbackAsync();
                            return null;
                        }

                        var mainAdminQuery =
                            from account in _context.UserAccounts
                            where account.IsMainAdmin
                            select account;

                        bool mainAdminExists =
                            await mainAdminQuery.AnyAsync();

                        if (mainAdminExists)
                        {
                            _logger.LogWarning(
                                "Main Admin provisioning rejected: Main Admin already exists.");

                            await transaction.RollbackAsync();
                            return null;
                        }

                        user = new UserAccount
                        {
                            GoogleSubject = subject,
                            Email = email,
                            FullName = fullName,
                            Role = "Admin",
                            IsActive = true,
                            IsMainAdmin = true
                        };

                        _context.UserAccounts.Add(user);

                        await _context.SaveChangesAsync();

                        _context.AdminProfiles.Add(new AdminProfile
                        {
                            UserId = user.UserId
                        });

                        _context.UserAccountAuditLogs.Add(
                            new UserAccountAuditLog
                            {
                                TargetUserId = user.UserId,
                                PerformedByUserId = user.UserId,
                                Action = "AdminCreated",
                                OldRole = null,
                                NewRole = "Admin",
                                OldIsActive = null,
                                NewIsActive = true
                            });

                        _logger.LogInformation(
                            "First Main Admin account provisioned successfully.");
                    }
                    else
                    {
                        if (!isUolEmail ||
                            string.IsNullOrWhiteSpace(fullName))
                        {
                            _logger.LogWarning(
                                "New account rejected: Only verified UOL students can self-register.");

                            await transaction.RollbackAsync();
                            return null;
                        }

                        var studentProfileQuery =
                            from student in _context.StudentProfiles
                            where student.UniversityEmail == email
                            select student;

                        var studentProfile =
                            await studentProfileQuery.SingleOrDefaultAsync();

                        if (studentProfile != null &&
                            studentProfile.UserId != null)
                        {
                            _logger.LogWarning(
                                "Student registration rejected: Profile already linked.");

                            await transaction.RollbackAsync();
                            return null;
                        }

                        user = new UserAccount
                        {
                            GoogleSubject = subject,
                            Email = email,
                            FullName = fullName,
                            Role = "Student",
                            IsActive = true,
                            IsMainAdmin = false
                        };

                        _context.UserAccounts.Add(user);

                        await _context.SaveChangesAsync();

                        if (studentProfile == null)
                        {
                            studentProfile = new StudentProfile
                            {
                                StudentName = fullName,
                                UniversityEmail = email
                            };

                            _context.StudentProfiles.Add(studentProfile);
                        }

                        studentProfile.UserId = user.UserId;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Get the latest audit ID for this account.
                // Any account-management change creates a new audit record.
                var sessionVersionQuery =
                    from audit in _context.UserAccountAuditLogs
                    where audit.TargetUserId == user.UserId
                    select (long?)audit.AuditId;

                long sessionVersion =
                    await sessionVersionQuery.MaxAsync() ?? 0L;

                var claims = new List<Claim>
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        user.UserId.ToString()),

                    new Claim(
                        ClaimTypes.Name,
                        user.FullName),

                    new Claim(
                        ClaimTypes.Email,
                        user.Email),

                    new Claim(
                        ClaimTypes.Role,
                        user.Role),

                    new Claim(
                        "IsMainAdmin",
                        user.IsMainAdmin.ToString().ToLowerInvariant()),

                    new Claim(
                        "SessionVersion",
                        sessionVersion.ToString())
                };

                // Add current library assignment for Staff.
                if (user.Role == "Staff" &&
                    user.StaffProfile != null)
                {
                    claims.Add(new Claim(
                        "LibraryId",
                        user.StaffProfile.LibraryId.ToString()));
                }

                // Add current library assignment for Library Manager.
                if (user.Role == "LibraryManager" &&
                    user.AdminProfile?.LibraryId.HasValue == true)
                {
                    claims.Add(new Claim(
                        "LibraryId",
                        user.AdminProfile.LibraryId.Value.ToString()));
                }

                var identity = new ClaimsIdentity(
                    claims,
                    "Application");

                return new ClaimsPrincipal(identity);
            }
            catch (DbUpdateException exception)
            {
                await transaction.RollbackAsync();

                _logger.LogError(
                    exception,
                    "Database update failed during Google authentication or account provisioning.");

                return null;
            }
            catch (Exception exception)
            {
                await transaction.RollbackAsync();

                _logger.LogError(
                    exception,
                    "Unexpected error during Google authentication.");

                throw;
            }
        }
    }
}
