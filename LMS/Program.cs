
using BLL.Extensions;
using BLL.Emailing;
using DAL.DB;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using System.Text.Json;

const string ExternalCookieScheme = "LMS.External";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddBusinessLogic(builder.Configuration);
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddHostedService<EmailNotificationWorker>();

// Authentication configuration.
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            CookieAuthenticationDefaults.AuthenticationScheme;
    })

    // Main LMS application cookie.
    .AddCookie(
        CookieAuthenticationDefaults.AuthenticationScheme,
        options =>
        {
            options.Cookie.Name = "LMS.Application";
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";

            options.Cookie.HttpOnly = true;
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);

            // Verify the current account whenever its cookie is used.
            options.Events = new CookieAuthenticationEvents
            {
                OnValidatePrincipal = async context =>
                {
                    var principal = context.Principal;

                    var userIdValue =
                        principal?.FindFirstValue(
                            ClaimTypes.NameIdentifier);

                    bool valid = int.TryParse(
                        userIdValue,
                        out int userId);

                    if (valid)
                    {
                        var db = context.HttpContext.RequestServices
                            .GetRequiredService<LmsDbContext>();

                        var account = await db.UserAccounts
                            .AsNoTracking()
                            .SingleOrDefaultAsync(
                                x => x.UserId == userId);

                        if (account == null || !account.IsActive)
                        {
                            valid = false;
                        }
                        else
                        {
                            var cookieRole =
                                principal!.FindFirstValue(
                                    ClaimTypes.Role);

                            var cookieMainAdmin =
                                principal.FindFirst("IsMainAdmin")?.Value;

                            var cookieSessionVersion =
                                principal.FindFirst("SessionVersion")?.Value;

                            var currentSessionVersion =
                                await db.UserAccountAuditLogs
                                    .Where(x => x.TargetUserId == userId)
                                    .Select(x => (int?)x.AuditId)
                                    .MaxAsync() ?? 0;

                            valid =
                                string.Equals(
                                    cookieRole,
                                    account.Role,
                                    StringComparison.Ordinal)
                                &&
                                string.Equals(
                                    cookieMainAdmin,
                                    account.IsMainAdmin.ToString()
                                        .ToLowerInvariant(),
                                    StringComparison.OrdinalIgnoreCase)
                                &&
                                int.TryParse(
                                    cookieSessionVersion,
                                    out int ticketVersion)
                                &&
                                ticketVersion == currentSessionVersion;

                            // Verify the current library assignment too.
                            if (valid && account.Role == "Staff")
                            {
                                var currentLibraryId =
                                    await db.StaffProfiles
                                        .AsNoTracking()
                                        .Where(x => x.UserId == userId)
                                        .Select(x => (int?)x.LibraryId)
                                        .SingleOrDefaultAsync();

                                var cookieLibraryId =
                                    principal.FindFirst("LibraryId")?.Value;

                                valid =
                                    currentLibraryId.HasValue
                                    &&
                                    int.TryParse(
                                        cookieLibraryId,
                                        out int ticketLibraryId)
                                    &&
                                    ticketLibraryId == currentLibraryId.Value;
                            }
                            else if (
                                valid &&
                                account.Role == "LibraryManager")
                            {
                                var currentLibraryId =
                                    await db.AdminProfiles
                                        .AsNoTracking()
                                        .Where(x => x.UserId == userId)
                                        .Select(x => x.LibraryId)
                                        .SingleOrDefaultAsync();

                                var cookieLibraryId =
                                    principal.FindFirst("LibraryId")?.Value;

                                valid =
                                    currentLibraryId.HasValue
                                    &&
                                    int.TryParse(
                                        cookieLibraryId,
                                        out int ticketLibraryId)
                                    &&
                                    ticketLibraryId == currentLibraryId.Value;
                            }
                        }
                    }

                    if (!valid)
                    {
                        // Remember why the authentication failed.
                        context.HttpContext.Items[
                            "LMS.InvalidSession"] = true;

                        context.RejectPrincipal();

                        // Remove the old application cookie.
                        await context.HttpContext.SignOutAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme);
                    }
                },

                // Invalid old sessions go to the public Home page.
                OnRedirectToLogin = context =>
                {
                    if (context.HttpContext.Items.ContainsKey(
                        "LMS.InvalidSession"))
                    {
                        context.Response.Redirect("/Home/Index");
                    }
                    else
                    {
                        context.Response.Redirect(context.RedirectUri);
                    }

                    return Task.CompletedTask;
                }
            };
        })

    // Temporary Google external identity cookie.
    .AddCookie(
        ExternalCookieScheme,
        options =>
        {
            options.Cookie.Name = "LMS.External";
            options.Cookie.HttpOnly = true;
            options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
            options.SlidingExpiration = false;
        })

    // Google authentication.
    .AddGoogle(options =>
    {
        options.SignInScheme = ExternalCookieScheme;

        options.ClientId = builder.Configuration[
            "Authentication:Google:ClientId"]!;

        options.ClientSecret = builder.Configuration[
            "Authentication:Google:ClientSecret"]!;

        options.CallbackPath = "/signin-google";

        options.Events.OnCreatingTicket = context =>
        {
            bool isEmailVerified =
                context.User.TryGetProperty(
                    "email_verified",
                    out var emailVerified)
                && emailVerified.ValueKind == JsonValueKind.True;

            context.Identity?.AddClaim(
                new Claim(
                    "google_email_verified",
                    isEmailVerified.ToString().ToLowerInvariant()));

            return Task.CompletedTask;
        };
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
