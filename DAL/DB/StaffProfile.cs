using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class StaffProfile
{
    public int StaffId { get; set; }

    public int UserId { get; set; }

    public int LibraryId { get; set; }

    public virtual Library Library { get; set; } = null!;

    public virtual ICollection<Loan> LoanIssuedByStaffs { get; set; } = new List<Loan>();

    public virtual ICollection<Loan> LoanReturnedByStaffs { get; set; } = new List<Loan>();

    public virtual UserAccount User { get; set; } = null!;
}
