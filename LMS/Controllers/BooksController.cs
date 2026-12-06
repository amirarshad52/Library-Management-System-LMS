
using BLL.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model.ViewModels;

namespace LMS.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<BooksController> _logger;

        private const long MaxCoverImageSize = 2 * 1024 * 1024;

        private static readonly string[] AllowedCoverExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public BooksController(
            IBookService bookService,
            IWebHostEnvironment environment,
            ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _environment = environment;
            _logger = logger;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search)
        {
            var books = await _bookService.GetBooksAsync(search);

            ViewBag.Search = search;

            return View(books);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookService.GetBookDetailsAsync(id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        [Authorize(Roles = "LibraryManager,Staff")]
        [HttpGet]
        public IActionResult Create()
        {
            if (IsMainAdmin())
                return Forbid();

            var model = new BookFormViewModel
            {
                TotalQuantity = 1,
                AssignedLibraryName = "Your assigned library"
            };

            return View(model);
        }

        [Authorize(Roles = "LibraryManager,Staff")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            BookFormViewModel model,
            IFormFile? coverImage)
        {
            if (IsMainAdmin())
                return Forbid();

            if (!TryGetUserId(out int userId))
                return Forbid();

            string? savedImagePath = null;

            ModelState.Remove(nameof(model.LibraryId));

            model.AssignedLibraryName = "Your assigned library";

            if (coverImage != null && coverImage.Length > 0)
            {
                string extension =
                    Path.GetExtension(coverImage.FileName)
                    .ToLowerInvariant();

                if (!AllowedCoverExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "coverImage",
                        "Only JPG, JPEG, PNG and WebP images are allowed.");
                }
                else if (coverImage.Length > MaxCoverImageSize)
                {
                    ModelState.AddModelError(
                        "coverImage",
                        "Cover image size must not exceed 2 MB.");
                }
                else
                {
                    try
                    {
                        string webRootPath =
                            _environment.WebRootPath ??
                            Path.Combine(
                                _environment.ContentRootPath,
                                "wwwroot");

                        string folderPath = Path.Combine(
                            webRootPath,
                            "Image",
                            "BookCover");

                        Directory.CreateDirectory(folderPath);

                        string fileName = $"{Guid.NewGuid():N}{extension}";

                        string fullPath = Path.Combine(
                            folderPath,
                            fileName);

                        await using (var stream = new FileStream(
                            fullPath,
                            FileMode.CreateNew))
                        {
                            await coverImage.CopyToAsync(stream);
                        }

                        savedImagePath = $"/Image/BookCover/{fileName}";

                        model.CoverImagePath = savedImagePath;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "Cover image upload failed for UserId {UserId}.",
                            userId);

                        ModelState.AddModelError(
                            "coverImage",
                            "The cover image could not be uploaded. Please try again.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                DeleteUploadedImage(savedImagePath);
                model.CoverImagePath = null;

                return View(model);
            }

            try
            {
                await _bookService.CreateBookWithCopiesAsync(
                    model,
                    userId,
                    User.IsInRole("Staff"),
                    User.IsInRole("LibraryManager"));

                TempData["SuccessMessage"] =
                    $"Book and {model.TotalQuantity} physical copy/copies created successfully.";

                if (User.IsInRole("Staff"))
                {
                    return RedirectToAction("Books", "Staff");
                }

                return RedirectToAction("Books", "LibraryManager");
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Book creation validation failed for UserId {UserId}.",
                    userId);

                DeleteUploadedImage(savedImagePath);
                model.CoverImagePath = null;

                ModelState.AddModelError(
                    string.Empty,
                    ex.Message);

                return View(model);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unauthorized book creation attempt by UserId {UserId}.",
                    userId);

                DeleteUploadedImage(savedImagePath);

                return Forbid();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Create Book failed. UserId: {UserId}, Title: {Title}, Quantity: {Quantity}",
                    userId,
                    model.Title,
                    model.TotalQuantity);

                DeleteUploadedImage(savedImagePath);
                model.CoverImagePath = null;

                ModelState.AddModelError(
                    string.Empty,
                    "The book could not be saved. Please check the application error log.");

                return View(model);
            }
        }

        [Authorize(Roles = "LibraryManager,Staff")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (IsMainAdmin())
                return Forbid();

            var book = await _bookService.GetBookDetailsAsync(id);

            if (book == null)
                return NotFound();

            var model = new BookFormViewModel
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                Isbn = book.Isbn,
                Publisher = book.Publisher,
                Description = book.Description,
                CoverImagePath = book.CoverImagePath,
                TotalQuantity = 1
            };

            return View(model);
        }

        [Authorize(Roles = "LibraryManager,Staff")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            BookFormViewModel model)
        {
            if (IsMainAdmin())
                return Forbid();

            if (id != model.BookId)
                return BadRequest();

            ModelState.Remove(nameof(model.LibraryId));
            ModelState.Remove(nameof(model.TotalQuantity));

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                bool updated = await _bookService.UpdateBookAsync(
                    id,
                    model);

                if (!updated)
                    return NotFound();

                TempData["SuccessMessage"] = "Book updated successfully.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    nameof(model.Isbn),
                    ex.Message);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Book update failed. BookId: {BookId}",
                    id);

                ModelState.AddModelError(
                    string.Empty,
                    "The book could not be updated. Please try again.");

                return View(model);
            }
        }

        private void DeleteUploadedImage(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            string fileName = Path.GetFileName(relativePath);

            if (string.IsNullOrWhiteSpace(fileName))
                return;

            string webRootPath =
                _environment.WebRootPath ??
                Path.Combine(
                    _environment.ContentRootPath,
                    "wwwroot");

            string folderPath = Path.Combine(
                webRootPath,
                "Image",
                "BookCover");

            string fullPath = Path.Combine(
                folderPath,
                fileName);

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        private bool TryGetUserId(out int userId)
        {
            string? userIdValue =
                User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(userIdValue, out userId);
        }

        private bool IsMainAdmin()
        {
            return string.Equals(
                User.FindFirst("IsMainAdmin")?.Value,
                "true",
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
