using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class UserLibraryTransferLog
{
    public int TransferId { get; set; }

    public int TargetUserId { get; set; }

    public int? OldLibraryId { get; set; }

    public int NewLibraryId { get; set; }

    public int PerformedByUserId { get; set; }

    public string? Reason { get; set; }

    public DateTime TransferredAt { get; set; }

    public virtual Library NewLibrary { get; set; } = null!;

    public virtual Library? OldLibrary { get; set; }

    public virtual UserAccount PerformedByUser { get; set; } = null!;

    public virtual UserAccount TargetUser { get; set; } = null!;
}
