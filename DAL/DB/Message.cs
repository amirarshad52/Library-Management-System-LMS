using System;
using System.Collections.Generic;

namespace DAL.DB;

public partial class Message
{
    public int MessageId { get; set; }

    public int SenderUserId { get; set; }

    public int RecipientUserId { get; set; }

    public string MessageText { get; set; } = null!;

    public DateTime SentAt { get; set; }

    public DateTime? ReadAt { get; set; }

    public virtual UserAccount RecipientUser { get; set; } = null!;

    public virtual UserAccount SenderUser { get; set; } = null!;
}
