
using BLL.Loans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.ViewModels;
using System.Security.Claims;

namespace LMS.Controllers
{
    [Authorize(Roles = "LibraryManager,Staff")]
    public class LoansController : Controller
    {
        private readonly ILoanService _service;

        public LoansController(ILoanService service)
        {
            _service = service;
        }

        private bool TryGetUserId(out int id)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out id);
        }

        private bool IsStaff => User.IsInRole("Staff");

        [HttpGet]
        public async Task<IActionResult> Issue(
            string? search,
            int? studentId)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            try
            {
                var model = await _service.GetIssuePageAsync(
                    userId,
                    IsStaff,
                    search,
                    studentId);

                return View(model);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Issue(
            IssueBookPageViewModel pageModel)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            var model = pageModel.IssueForm
                ?? new IssueLoanViewModel();

            if (!ModelState.IsValid)
            {
                var page = await _service.GetIssuePageAsync(
                    userId,
                    IsStaff,
                    model.Search,
                    model.StudentId);

                page.IssueForm = model;

                return View(page);
            }

            try
            {
                await _service.IssueAsync(
                    userId,
                    IsStaff,
                    model);

                TempData["SuccessMessage"] =
                    "Book issued successfully. Email notification is queued.";

                return RedirectToAction(
                    nameof(Issue),
                    new { studentId = model.StudentId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);

                var page = await _service.GetIssuePageAsync(
                    userId,
                    IsStaff,
                    model.Search,
                    model.StudentId);

                page.IssueForm = model;

                return View(page);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProvisionalStudent(
            string fullName,
            string universityEmail,
            string? search)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            try
            {
                int studentId =
                    await _service.CreateProvisionalStudentAsync(
                        userId,
                        IsStaff,
                        fullName,
                        universityEmail);

                TempData["SuccessMessage"] =
                    "Student profile created. You can now issue a book.";

                return RedirectToAction(
                    nameof(Issue),
                    new { studentId });
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return RedirectToAction(
                    nameof(Issue),
                    new { search = search ?? universityEmail });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Return(
            string? search,
            int? studentId)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            try
            {
                var model = await _service.GetReturnPageAsync(
                    userId,
                    IsStaff,
                    search,
                    studentId);

                return View(model);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(
            int loanId,
            string? search,
            int? studentId)
        {
            if (!TryGetUserId(out int userId))
                return Forbid();

            try
            {
                bool returned = await _service.ReturnAsync(
                    userId,
                    IsStaff,
                    loanId);

                TempData[returned ? "SuccessMessage" : "ErrorMessage"] =
                    returned
                        ? "Book returned successfully. Email notification is queued."
                        : "Active loan was not found in your assigned library.";
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            return RedirectToAction(
                nameof(Return),
                new { search, studentId });
        }
    }
}
