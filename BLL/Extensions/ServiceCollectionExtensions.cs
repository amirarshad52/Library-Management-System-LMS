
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

            services.AddScoped<
                IAuthenticationService,
                AuthenticationService>();

            services.AddScoped<
                IDashboardService,
                DashboardService>();

            services.AddScoped<
                IBookService,
                BookService>();

            services.AddScoped<
                IBookCopyService,
                BookCopyService>();

            // System Admin management of Library Managers
            services.AddScoped<
                IAdminManagementService,
                AdminManagementService>();

            // System Admin management of Staff
            services.AddScoped<
                IStaffManagementService,
                StaffManagementService>();

            services.AddScoped<ILibraryStaffManagementService, LibraryStaffManagementService>();

            services.AddScoped<ILoanService, LoanService>();

            services.AddScoped<IChatService, ChatService>();

            services.AddScoped<IReportsService, ReportsService>();
            services.AddScoped<IStudentPortalService, StudentPortalService>();

            services.AddScoped<
                IAccountProfileService,
                AccountProfileService>();

            return services;
        }
    }
}
