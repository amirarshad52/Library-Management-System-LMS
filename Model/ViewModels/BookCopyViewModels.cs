using System.ComponentModel.DataAnnotations;

namespace Model.ViewModels
{
    public class BookCopyIndexViewModel
    {
        public bool IsMainAdmin { get; set; }

        public string? Search { get; set; }

        public string? StatusFilter { get; set; }

        public string? AssignedLibraryName { get; set; }

        public int TotalCopies { get; set; }

        public List<BookCopyListItemViewModel> BookCopies { get; set; } = new();

        public BookCopyFormViewModel AddCopy { get; set; } = new();
    }

    public class BookCopyListItemViewModel
    {
        public int CopyId { get; set; }

        public int BookId { get; set; }

        public string BookTitle { get; set; } = string.Empty;

        public int LibraryId { get; set; }

        public string LibraryName { get; set; } = string.Empty;

        public string CopyCode { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public bool HasActiveLoan { get; set; }
    }

    public class BookCopyFormViewModel
    {
        public int CopyId { get; set; }

        [Required(ErrorMessage = "Please select a book.")]
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }

        [Range(1, int.MaxValue)]
        public int LibraryId { get; set; }

        [Required(ErrorMessage = "Copy code is required.")]
        [StringLength(50)]
        public string CopyCode { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Available";

        public bool IsStaff { get; set; }

        public List<BookOptionViewModel> Books { get; set; } = new();

        public List<LibraryOptionViewModel> Libraries { get; set; } = new();
    }

    public class BookOptionViewModel
    {
        public int BookId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;
    }

    public class LibraryOptionViewModel
    {
        public int LibraryId { get; set; }

        public string LibraryName { get; set; } = string.Empty;
    }
}