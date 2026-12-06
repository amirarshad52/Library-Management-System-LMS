
namespace Model.ViewModels
{
    public class BookListItemViewModel
    {
        public int BookId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string? Isbn { get; set; }

        public string? Publisher { get; set; }

        public string? CoverImagePath { get; set; }

        public int TotalCopies { get; set; }

        public int AvailableCopies { get; set; }
    }

    public class BookDetailsViewModel
    {
        public int BookId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string? Isbn { get; set; }

        public string? Publisher { get; set; }

        public string? Description { get; set; }

        public string? CoverImagePath { get; set; }

        public int TotalCopies { get; set; }

        public int AvailableCopies { get; set; }

        public int IssuedCopies { get; set; }

        public int MaintenanceCopies { get; set; }

        public List<LibraryBookCopySummaryViewModel> LibraryAvailability
        {
            get;
            set;
        } = new();
    }

    public class LibraryBookCopySummaryViewModel
    {
        public int LibraryId { get; set; }

        public string LibraryName { get; set; } = string.Empty;

        public int TotalCopies { get; set; }

        public int AvailableCopies { get; set; }

        public int IssuedCopies { get; set; }

        public int MaintenanceCopies { get; set; }
    }
}
