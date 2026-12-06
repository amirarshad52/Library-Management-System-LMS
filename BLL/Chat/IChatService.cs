
using Model.ViewModels;

namespace BLL.Chat
{
    public interface IChatService
    {
        Task<ChatIndexViewModel> GetChatAsync(
            int userId,
            string role,
            int? contactId);

        Task SendAsync(
            int senderId,
            string role,
            SendMessageViewModel model);

        Task<Dictionary<int, int>> GetUnreadCountsAsync(
            int userId,
            string role);

        Task<List<ChatMessageViewModel>> GetMessagesAfterAsync(
            int userId,
            string role,
            int contactId,
            int lastMessageId);
    }
}
