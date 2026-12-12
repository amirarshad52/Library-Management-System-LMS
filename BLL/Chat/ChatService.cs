
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

using DAL.Queries;
namespace BLL.Chat
{
    public class ChatService
    {
        private readonly ChatQueries _queries;
        public ChatService(LmsDbContext db)
        {
            _queries = new ChatQueries(db);
        }

        public Task<ChatIndexViewModel> GetChatAsync(
            int userId,
            string role,
            int? contactId)
            => _queries.GetChatAsync(userId, role, contactId);

        public Task SendAsync(
            int senderId,
            string role,
            SendMessageViewModel model)
            => _queries.SendAsync(senderId, role, model);

        public Task<Dictionary<int, int>> GetUnreadCountsAsync(
            int userId,
            string role)
            => _queries.GetUnreadCountsAsync(userId, role);

        public Task<List<ChatMessageViewModel>> GetMessagesAfterAsync(
            int userId,
            string role,
            int contactId,
            int lastMessageId)
            => _queries.GetMessagesAfterAsync(userId, role, contactId, lastMessageId);
    }
}
