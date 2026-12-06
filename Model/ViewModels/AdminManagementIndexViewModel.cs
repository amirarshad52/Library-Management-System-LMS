using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Model.ViewModels
{
    public class AdminManagementIndexViewModel
    {
        public int TotalLibraryManagers { get; set; }

        public int ActiveLibraryManagers { get; set; }

        public int InactiveLibraryManagers { get; set; }

        public List<LibraryManagerListItemViewModel> LibraryManagers { get; set; } = [];

        public List<LibraryOptionViewModel> Libraries { get; set; } = [];

        public CreateLibraryManagerViewModel NewLibraryManager { get; set; } = new();
    }

    public class LibraryManagerListItemViewModel
    {
        public int UserId { get; set; }

        public int AdminId { get; set; }

        public int? LibraryId { get; set; }

        public string LibraryName { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public class CreateLibraryManagerViewModel
    {
        [Required(ErrorMessage = "Library Manager name is required.")]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Select a library.")]
        public int LibraryId { get; set; }
    }

    public class CreateLibraryViewModel
    {
        [Required(ErrorMessage = "Library name is required.")]
        [StringLength(150, ErrorMessage = "Library name cannot exceed 150 characters.")]
        public string LibraryName { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Location cannot exceed 255 characters.")]
        public string? Location { get; set; }
    }

    public class LibraryManagementViewModel
    {
        public List<LibraryOptionViewModel> Libraries { get; set; } = [];

        public CreateLibraryViewModel NewLibrary { get; set; } = new();
    }
}