using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class AdminProfile
{
    public int AdminId { get; set; }

    public int UserId { get; set; }

    public int? LibraryId { get; set; }

    public virtual Library? Library { get; set; }

    public virtual UserAccount User { get; set; } = null!;
}
