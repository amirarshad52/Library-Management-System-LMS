using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class Library
{
    public int LibraryId { get; set; }

    public string LibraryName { get; set; } = null!;

    public string? Location { get; set; }

    public virtual ICollection<AdminProfile> AdminProfiles { get; set; } = new List<AdminProfile>();

    public virtual ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();

    public virtual ICollection<StaffProfile> StaffProfiles { get; set; } = new List<StaffProfile>();

    public virtual ICollection<UserLibraryTransferLog> UserLibraryTransferLogNewLibraries { get; set; } = new List<UserLibraryTransferLog>();

    public virtual ICollection<UserLibraryTransferLog> UserLibraryTransferLogOldLibraries { get; set; } = new List<UserLibraryTransferLog>();
}
