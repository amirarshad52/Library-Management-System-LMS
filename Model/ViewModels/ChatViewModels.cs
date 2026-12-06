
namespace Model.ViewModels
{
    public class ChatIndexViewModel
    {
        public int CurrentUserId { get; set; }

        public int? SelectedUserId { get; set; }

        public string SelectedUserName { get; set; } = string.Empty;

        public int? SelectedContactId
        {
            get => SelectedUserId;
            set => SelectedUserId = value;
        }

        public string CurrentUserName { get; set; } = string.Empty;

        public string CurrentUserRole { get; set; } = string.Empty;

        public List<ChatContactViewModel> Contacts { get; set; } = new();

        public List<ChatMessageViewModel> Messages { get; set; } = new();

        public int TotalUnreadCount { get; set; }
    }

    public class ChatContactViewModel
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public int UnreadCount { get; set; }

        public string? LastMessage { get; set; }

        public DateTime? LastMessageAt { get; set; }

        public bool IsOnline { get; set; }
    }

    public class ChatMessageViewModel
    {
        public int MessageId { get; set; }

        public int SenderUserId { get; set; }

        public int RecipientUserId { get; set; }

        public string SenderName { get; set; } = string.Empty;

        public string MessageText { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }

        public DateTime? ReadAt { get; set; }

        public bool IsMine { get; set; }
    }

    public class SendMessageViewModel
    {
        public int RecipientUserId { get; set; }

        public string MessageText { get; set; } = string.Empty;
    }
}
