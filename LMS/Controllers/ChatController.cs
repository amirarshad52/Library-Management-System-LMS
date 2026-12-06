using BLL.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.ViewModels;
using System.Security.Claims;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin,LibraryManager,Staff")]
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        private bool UserId(out int id)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out id);
        }

        public async Task<IActionResult> Index(int? contactId)
        {
            if (!UserId(out var userId))
                return Forbid();

            try
            {
                var model = await _chatService.GetChatAsync(
                    userId,
                    User.FindFirstValue(ClaimTypes.Role) ?? "",
                    contactId);

                return View(model);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(SendMessageViewModel model)
        {
            if (!UserId(out var userId))
                return Forbid();

            if (!ModelState.IsValid)
                return RedirectToAction(
                    nameof(Index),
                    new { contactId = model.RecipientUserId });

            try
            {
                await _chatService.SendAsync(
                    userId,
                    User.FindFirstValue(ClaimTypes.Role) ?? "",
                    model);

                TempData["SuccessMessage"] = "Message sent.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            return RedirectToAction(
                nameof(Index),
                new { contactId = model.RecipientUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendAjax(
            SendMessageViewModel model)
        {
            if (!UserId(out var userId))
                return Unauthorized();

            if (!ModelState.IsValid)
                return BadRequest(new { message = "Please enter a valid message." });

            try
            {
                await _chatService.SendAsync(
                    userId,
                    User.FindFirstValue(ClaimTypes.Role) ?? "",
                    model);

                return Json(new { success = true });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet]
        public async Task<IActionResult> UnreadCounts()
        {
            if (!UserId(out var userId))
                return Unauthorized();

            try
            {
                var counts = await _chatService.GetUnreadCountsAsync(
                    userId,
                    User.FindFirstValue(ClaimTypes.Role) ?? "");

                return Json(counts);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Updates(
            int contactId,
            int lastMessageId = 0)
        {
            if (!UserId(out var userId))
                return Unauthorized();

            try
            {
                var role = User.FindFirstValue(ClaimTypes.Role) ?? "";

                var messages = await _chatService.GetMessagesAfterAsync(
                    userId,
                    role,
                    contactId,
                    lastMessageId);

                var unreadCounts = await _chatService.GetUnreadCountsAsync(
                    userId,
                    role);

                return Json(new
                {
                    messages,
                    unreadCounts
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}