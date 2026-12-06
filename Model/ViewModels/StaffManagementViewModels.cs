using System.ComponentModel.DataAnnotations;

namespace Model.ViewModels
{
    public class StaffManagementViewModel
    {
        public int TotalStaff { get; set; }
        public int ActiveStaff { get; set; }
        public int InactiveStaff { get; set; }

        public List<StaffListItemViewModel> StaffMembers { get; set; } = new();
        public List<StaffLibraryOptionViewModel> Libraries { get; set; } = new();

        public CreateStaffViewModel NewStaff { get; set; } = new();
    }

    public class StaffListItemViewModel
    {
        public int UserId { get; set; }
        public int StaffId { get; set; }
        public int LibraryId { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string LibraryName { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateStaffViewModel
    {
        [Required(ErrorMessage = "Staff name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please select a library.")]
        public int LibraryId { get; set; }
    }

    public class StaffLibraryOptionViewModel
    {
        public int LibraryId { get; set; }
        public string LibraryName { get; set; } = string.Empty;
    }
}