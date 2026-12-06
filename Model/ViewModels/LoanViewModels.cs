using System.ComponentModel.DataAnnotations;

namespace Model.ViewModels
{
    public class LoanIndexViewModel
    {
        public List<LoanListItemViewModel> ActiveLoans { get; set; } = new();
        public List<LoanListItemViewModel> ReturnedLoans { get; set; } = new();
    }

    public class LoanListItemViewModel
    {
        public int LoanId { get; set; }
        public int CopyId { get; set; }
        public string CopyCode { get; set; } = "";
        public string BookTitle { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string StudentEmail { get; set; } = "";
        public string LibraryName { get; set; } = "";
        public DateTime IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "";
    }

    public class IssueLoanViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a student.")]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select an available book copy.")]
        public int CopyId { get; set; }

        [Required]
        public DateOnly DueDate { get; set; } =
            DateOnly.FromDateTime(DateTime.Today.AddDays(14));

        public string? Search { get; set; }
    }

    public class StudentSearchResultViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public string UniversityEmail { get; set; } = "";
    }

    public class AvailableCopyOptionViewModel
    {
        public int CopyId { get; set; }
        public string CopyCode { get; set; } = "";
        public string BookTitle { get; set; } = "";
        public string Author { get; set; } = "";
    }

    public class IssueBookPageViewModel
    {
        public string LibraryName { get; set; } = "";
        public string? Search { get; set; }

        public List<StudentSearchResultViewModel> Students { get; set; } = new();

        public StudentSearchResultViewModel? SelectedStudent { get; set; }

        public List<LoanListItemViewModel> ActiveLoans { get; set; } = new();

        public List<AvailableCopyOptionViewModel> AvailableCopies { get; set; } = new();

        public int ActiveLoanCount { get; set; }

        public bool HasOverdueLoan { get; set; }

        public bool CanIssue { get; set; }

        public IssueLoanViewModel IssueForm { get; set; } = new();
    }

    public class ReturnBookPageViewModel
    {
        public string LibraryName { get; set; } = "";
        public string? Search { get; set; }

        public List<StudentSearchResultViewModel> Students { get; set; } = new();

        public StudentSearchResultViewModel? SelectedStudent { get; set; }

        public List<LoanListItemViewModel> ActiveLoans { get; set; } = new();
    }
}