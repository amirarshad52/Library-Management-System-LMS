using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class BookCopy
{
    public int CopyId { get; set; }

    public int BookId { get; set; }

    public int LibraryId { get; set; }

    public string CopyCode { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual Book Book { get; set; } = null!;

    public virtual Library Library { get; set; } = null!;

    public virtual Loan? Loan { get; set; }
}
