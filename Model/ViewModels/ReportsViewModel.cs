namespace Model.ViewModels
{
    public class ReportsViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalCopies { get; set; }
        public int TotalIssued { get; set; }
        public int TotalReturned { get; set; }
        public int CurrentlyBorrowed { get; set; }
        public int OverdueBooks { get; set; }
        public int MaintenanceCopies { get; set; }

        public List<MonthlyLoanReportViewModel> MonthlyLoans { get; set; } = new();
        public List<LibraryReportViewModel> Libraries { get; set; } = new();
        public List<TopBookReportViewModel> TopBooks { get; set; } = new();
        public List<OverdueLoanReportViewModel> OverdueLoans { get; set; } = new();
        public List<RecentLoanReportViewModel> RecentLoans { get; set; } = new();
    }

    public class MonthlyLoanReportViewModel
    {
        public string Month { get; set; } = "";
        public int Issued { get; set; }
        public int Returned { get; set; }
    }

    public class LibraryReportViewModel
    {
        public string LibraryName { get; set; } = "";
        public int TotalCopies { get; set; }
        public int Borrowed { get; set; }
        public int Available { get; set; }
    }

    public class TopBookReportViewModel
    {
        public string Title { get; set; } = "";
        public int BorrowCount { get; set; }
    }

    public class OverdueLoanReportViewModel
    {
        public int LoanId { get; set; }
        public string StudentName { get; set; } = "";
        public string BookTitle { get; set; } = "";
        public string LibraryName { get; set; } = "";
        public DateOnly DueDate { get; set; }
        public int DaysOverdue { get; set; }
    }

    public class RecentLoanReportViewModel
    {
        public int LoanId { get; set; }
        public string StudentName { get; set; } = "";
        public string BookTitle { get; set; } = "";
        public string LibraryName { get; set; } = "";
        public DateTime IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "";
    }
}