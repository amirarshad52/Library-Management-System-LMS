using System.ComponentModel.DataAnnotations;

namespace Model.ViewModels
{
    public class BookFormViewModel
    {
        public int BookId { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Isbn { get; set; }

        [StringLength(150)]
        public string? Publisher { get; set; }

        public string? Description { get; set; }

        [StringLength(500)]
        public string? CoverImagePath { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a library.")]
        public int LibraryId { get; set; }

        [Range(1, 500, ErrorMessage = "Quantity must be between 1 and 500.")]
        public int TotalQuantity { get; set; } = 1;

        public string? AssignedLibraryName { get; set; }
    }
}