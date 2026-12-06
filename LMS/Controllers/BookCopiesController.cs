using BLL.BookCopies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.ViewModels;
using System.Security.Claims;

namespace LMS.Controllers
{
    [Authorize(Roles = "LibraryManager,Staff")]
    public class BookCopiesController : Controller
    {
        private readonly IBookCopyService _bookCopyService;

        public BookCopiesController(IBookCopyService bookCopyService)
        {
            _bookCopyService = bookCopyService;
        }

        // Manage Copies page.
        [HttpGet]
        public async Task<IActionResult> Index(
            string? search,
            string? status)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            bool isStaff = User.IsInRole("Staff");
            bool isLibraryManager = User.IsInRole("LibraryManager");

            try
            {
                var model = await _bookCopyService.GetBookCopiesAsync(
                    userId,
                    isStaff,
                    false,
                    isLibraryManager,
                    search,
                    status);

                // Load the Add New Copy form data for the same page.
                var formData = await _bookCopyService.GetCreateFormAsync(
                    userId,
                    isStaff,
                    isLibraryManager);

                model.AddCopy = formData;
                model.Search = search;
                model.StatusFilter = status;
                model.IsMainAdmin = false;

                if (formData.Libraries != null &&
                    formData.Libraries.Count > 0)
                {
                    model.AssignedLibraryName =
                        formData.Libraries[0].LibraryName;
                }

                return View(model);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // Add a physical copy from the existing shared catalogue.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCopy(
            BookCopyFormViewModel model)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            bool isStaff = User.IsInRole("Staff");
            bool isLibraryManager = User.IsInRole("LibraryManager");

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Please select a book and enter a valid copy code.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _bookCopyService.CreateBookCopyAsync(
                    model,
                    userId,
                    isStaff,
                    isLibraryManager);

                TempData["SuccessMessage"] =
                    "New book copy added successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // Only Available and Maintenance can be selected manually.
        // Issued status is controlled by the loan workflow.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(
            int copyId,
            string status)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            bool isStaff = User.IsInRole("Staff");
            bool isLibraryManager = User.IsInRole("LibraryManager");

            try
            {
                bool updated = await _bookCopyService.ChangeCopyStatusAsync(
                    copyId,
                    status,
                    userId,
                    isStaff,
                    isLibraryManager);

                if (!updated)
                {
                    TempData["ErrorMessage"] =
                        "The selected copy could not be found.";
                }
                else
                {
                    TempData["SuccessMessage"] =
                        "Copy status updated successfully.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TryGetUserId(out int userId)
        {
            string? userIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(userIdValue, out userId);
        }
    }
}