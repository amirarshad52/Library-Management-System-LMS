
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BLLAuthenticationService =
    BLL.Authentication.IAuthenticationService;

namespace LMS.Controllers
{
    public class AccountController : Controller
    {
        private const string ExternalCookieScheme = "LMS.External";

        private readonly BLLAuthenticationService _authenticationService;

        public AccountController(
            BLLAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        // Display Login Page.
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Start Google Sign-In.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin()
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action(
                    nameof(GoogleResponse),
                    "Account")
            };

            return Challenge(
                properties,
                GoogleDefaults.AuthenticationScheme);
        }

        // Handle Google response.
        [HttpGet]
        public async Task<IActionResult> GoogleResponse()
        {
            var externalResult =
                await HttpContext.AuthenticateAsync(
                    ExternalCookieScheme);

            if (!externalResult.Succeeded ||
                externalResult.Principal == null)
            {
                await HttpContext.SignOutAsync(
                    ExternalCookieScheme);

                TempData["LoginError"] =
                    "Google sign-in could not be completed. Please try again.";

                return RedirectToAction(nameof(Login));
            }

            var applicationPrincipal =
                await _authenticationService.AuthenticateGoogleUserAsync(
                    externalResult.Principal);

            // Remove temporary external identity.
            await HttpContext.SignOutAsync(
                ExternalCookieScheme);

            if (applicationPrincipal == null)
            {
                TempData["LoginError"] =
                    "Your account could not be verified or is inactive. " +
                    "Please contact Library Administration.";

                return RedirectToAction(nameof(Login));
            }

            // Read role and system Admin status from database-backed claims.
            var role = applicationPrincipal.FindFirst(
                ClaimTypes.Role)?.Value;

            var isMainAdmin = string.Equals(
                applicationPrincipal.FindFirst("IsMainAdmin")?.Value,
                "true",
                StringComparison.OrdinalIgnoreCase);

            // Only the system Admin account can carry the system Admin flag.
            if (isMainAdmin && role != "Admin")
            {
                return Forbid();
            }

            // Create LMS application session.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                applicationPrincipal,
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    AllowRefresh = true
                });

            // Redirect according to the provisioned LMS role.
            if (role == "Admin" && isMainAdmin)
                return RedirectToAction("Index", "Admin");

            if (role == "LibraryManager")
                return RedirectToAction("Index", "LibraryManager");

            if (role == "Staff")
                return RedirectToAction("Index", "Staff");

            if (role == "Student")
                return RedirectToAction("Index", "Student");

            // Unknown role: terminate the application session.
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return Forbid();
        }

        // Logout.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignOutAsync(
                ExternalCookieScheme);

            return RedirectToAction(
                "Index",
                "Home");
        }

        // Access denied.
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return StatusCode(
                StatusCodes.Status403Forbidden);
        }
    }
}
