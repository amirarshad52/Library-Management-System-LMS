using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class StudentProfile
{
    public int StudentId { get; set; }

    public int? UserId { get; set; }

    public string StudentName { get; set; } = null!;

    public string UniversityEmail { get; set; } = null!;

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public virtual UserAccount? User { get; set; }
}
