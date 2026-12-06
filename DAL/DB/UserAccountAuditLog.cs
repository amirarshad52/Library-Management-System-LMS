using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class UserAccountAuditLog
{
    public int AuditId { get; set; }

    public int TargetUserId { get; set; }

    public int PerformedByUserId { get; set; }

    public string Action { get; set; } = null!;

    public string? OldRole { get; set; }

    public string? NewRole { get; set; }

    public bool? OldIsActive { get; set; }

    public bool? NewIsActive { get; set; }

    public DateTime ChangedAt { get; set; }

    public virtual UserAccount PerformedByUser { get; set; } = null!;

    public virtual UserAccount TargetUser { get; set; } = null!;
}
