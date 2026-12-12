
using BLL.AdminManagement;
using BLL.Authentication;
using BLL.Books;
using BLL.BookCopies;
using BLL.Dashboard;
using BLL.Loans;
using BLL.Chat;
using DAL.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BLL.Reports;
using BLL.AccountProfile;
using BLL.StudentPortal;

namespace BLL.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessLogic(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDataAccess(configuration);

            services.AddScoped<AuthenticationService>();

            services.AddScoped<DashboardService>();

            services.AddScoped<BookService>();

            services.AddScoped<BookCopyService>();

            // System Admin management of Library Managers
            services.AddScoped<AdminManagementService>();

            // System Admin management of Staff
            services.AddScoped<StaffManagementService>();

            services.AddScoped<LibraryStaffManagementService>();

            services.AddScoped<LoanService>();

            services.AddScoped<ChatService>();

            services.AddScoped<ReportsService>();
            services.AddScoped<StudentPortalService>();

            services.AddScoped<AccountProfileService>();

            return services;
        }
    }
}
