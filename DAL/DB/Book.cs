using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class Book
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public string? Isbn { get; set; }

    public string? Publisher { get; set; }

    public string? Description { get; set; }

    public string? CoverImagePath { get; set; }

    public virtual ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
}
