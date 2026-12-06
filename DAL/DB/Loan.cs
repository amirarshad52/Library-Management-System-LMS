using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class Loan
{
    public int LoanId { get; set; }

    public int StudentId { get; set; }

    public int CopyId { get; set; }

    public int? IssuedByStaffId { get; set; }

    public int? ReturnedByStaffId { get; set; }

    public DateTime IssueDate { get; set; }

    public DateOnly DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public int? IssuedByUserId { get; set; }

    public int? ReturnedByUserId { get; set; }

    public virtual BookCopy Copy { get; set; } = null!;

    public virtual ICollection<EmailNotification> EmailNotifications { get; set; } = new List<EmailNotification>();

    public virtual StaffProfile? IssuedByStaff { get; set; }

    public virtual UserAccount? IssuedByUser { get; set; }

    public virtual StaffProfile? ReturnedByStaff { get; set; }

    public virtual UserAccount? ReturnedByUser { get; set; }

    public virtual StudentProfile Student { get; set; } = null!;
}
