namespace Model.ViewModels
{
    public class StudentLoanItemViewModel
    {
        public int LoanId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string CopyCode { get; set; } = string.Empty;
        public string LibraryName { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class StudentDashboardViewModel
    {
        public string StudentName { get; set; } = string.Empty;
        public int ActiveLoans { get; set; }
        public int OverdueLoans { get; set; }
        public int TotalLoans { get; set; }
        public List<StudentLoanItemViewModel> RecentLoans { get; set; } = new();
    }
}
