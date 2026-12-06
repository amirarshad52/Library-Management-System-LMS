
namespace Model.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalLibraries { get; set; }
        public int TotalCopies { get; set; }
        public int CurrentlyBorrowed { get; set; }

        public int MyActiveLoans { get; set; }
        public int MyReturnedLoans { get; set; }
        public int MyOverdueLoans { get; set; }

        public int AvailableCopies { get; set; }
        public int MaintenanceCopies { get; set; }
        public int ReturnedBooks { get; set; }

        public List<LibraryDashboardItemViewModel> Libraries { get; set; } = new();
        public List<MonthlyLoanActivityViewModel> MonthlyActivity { get; set; } = new();
        public List<RecentLoanActivityViewModel> RecentLoans { get; set; } = new();
    }

    public class LibraryDashboardItemViewModel
    {
        public int LibraryId { get; set; }
        public string LibraryName { get; set; } = string.Empty;
        public int TotalBooks { get; set; }
        public int TotalCopies { get; set; }
        public int BorrowedBooks { get; set; }
        public int ReturnedBooks { get; set; }
    }

    public class MonthlyLoanActivityViewModel
    {
        public string Month { get; set; } = string.Empty;
        public int Issued { get; set; }
        public int Returned { get; set; }
    }

    public class RecentLoanActivityViewModel
    {
        public int LoanId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public string CopyCode { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
