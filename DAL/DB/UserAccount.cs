using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class UserAccount
{
    public int UserId { get; set; }

    public string? GoogleSubject { get; set; }

    public string Email { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsActive { get; set; }

    public bool IsMainAdmin { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual AdminProfile? AdminProfile { get; set; }

    public virtual ICollection<Loan> LoanIssuedByUsers { get; set; } = new List<Loan>();

    public virtual ICollection<Loan> LoanReturnedByUsers { get; set; } = new List<Loan>();

    public virtual ICollection<Message> MessageRecipientUsers { get; set; } = new List<Message>();

    public virtual ICollection<Message> MessageSenderUsers { get; set; } = new List<Message>();

    public virtual StaffProfile? StaffProfile { get; set; }

    public virtual StudentProfile? StudentProfile { get; set; }

    public virtual ICollection<UserAccountAuditLog> UserAccountAuditLogPerformedByUsers { get; set; } = new List<UserAccountAuditLog>();

    public virtual ICollection<UserAccountAuditLog> UserAccountAuditLogTargetUsers { get; set; } = new List<UserAccountAuditLog>();

    public virtual ICollection<UserLibraryTransferLog> UserLibraryTransferLogPerformedByUsers { get; set; } = new List<UserLibraryTransferLog>();

    public virtual ICollection<UserLibraryTransferLog> UserLibraryTransferLogTargetUsers { get; set; } = new List<UserLibraryTransferLog>();
}
