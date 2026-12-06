using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class EmailNotification
{
    public int NotificationId { get; set; }

    public int LoanId { get; set; }

    public string RecipientEmail { get; set; } = null!;

    public string NotificationType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? SentAt { get; set; }

    public string? ErrorMessage { get; set; }

    public virtual Loan Loan { get; set; } = null!;
}
