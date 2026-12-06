
using DAL.DB;
using Microsoft.EntityFrameworkCore;
using Model.ViewModels;

namespace BLL.Chat
{
    public class ChatService : IChatService
    {
        private readonly LmsDbContext _db;

        public ChatService(LmsDbContext db)
        {
            _db = db;
        }

        private async Task<int?> LibraryId(int userId, string role)
        {
            if (role == "LibraryManager")
            {
                var libraryQuery =
                    from profile in _db.AdminProfiles
                    where profile.UserId == userId
                    select profile.LibraryId;

                return await libraryQuery.SingleOrDefaultAsync();
            }

            if (role == "Staff")
            {
                var libraryQuery =
                    from profile in _db.StaffProfiles
                    where profile.UserId == userId
                    select (int?)profile.LibraryId;

                return await libraryQuery.SingleOrDefaultAsync();
            }

            return null;
        }

        private async Task<List<int>> AllowedContacts(
            int userId,
            string role)
        {
            var activeContacts =
                from account in _db.UserAccounts.AsNoTracking()
                where account.IsActive
                      && account.UserId != userId
                      && (
                          account.Role == "Admin"
                          || account.Role == "LibraryManager"
                          || account.Role == "Staff"
                      )
                select account;

            if (role == "Admin")
            {
                var adminContactsQuery =
                    from account in activeContacts
                    select account.UserId;

                return await adminContactsQuery.ToListAsync();
            }

            if (role != "LibraryManager" && role != "Staff")
            {
                throw new UnauthorizedAccessException();
            }

            var libraryId = await LibraryId(userId, role);

            if (!libraryId.HasValue)
            {
                throw new UnauthorizedAccessException(
                    "Your account is not assigned to a library.");
            }

            var staffIdsQuery =
                from profile in _db.StaffProfiles
                where profile.LibraryId == libraryId.Value
                select profile.UserId;

            var staffIds = await staffIdsQuery.ToListAsync();

            var managerIdsQuery =
                from profile in _db.AdminProfiles
                where profile.LibraryId == libraryId.Value
                select profile.UserId;

            var managerIds = await managerIdsQuery.ToListAsync();

            var allowedContactsQuery =
                from account in activeContacts
                where account.Role == "Admin"
                      || (
                          account.Role == "Staff"
                          && staffIds.Contains(account.UserId)
                      )
                      || (
                          account.Role == "LibraryManager"
                          && managerIds.Contains(account.UserId)
                      )
                select account.UserId;

            return await allowedContactsQuery.ToListAsync();
        }

        public async Task<ChatIndexViewModel> GetChatAsync(
            int userId,
            string role,
            int? contactId)
        {
            var allowed = await AllowedContacts(userId, role);

            var unreadCounts = await GetUnreadCountsAsync(userId, role);

            var contactsQuery =
                from account in _db.UserAccounts.AsNoTracking()
                where allowed.Contains(account.UserId)
                orderby account.FullName
                select new ChatContactViewModel
                {
                    UserId = account.UserId,
                    FullName = account.FullName,
                    Email = account.Email,
                    Role = account.Role
                };

            var contacts = await contactsQuery.ToListAsync();

            foreach (var contact in contacts)
            {
                contact.UnreadCount =
                    unreadCounts.GetValueOrDefault(contact.UserId);
            }

            var model = new ChatIndexViewModel
            {
                CurrentUserId = userId,
                CurrentUserRole = role,
                Contacts = contacts,
                TotalUnreadCount = unreadCounts.Values.Sum(),
                SelectedUserId = contactId
            };

            if (!contactId.HasValue)
            {
                return model;
            }

            if (!allowed.Contains(contactId.Value))
            {
                throw new UnauthorizedAccessException();
            }

            var selectedContactQuery =
                from contact in contacts
                where contact.UserId == contactId.Value
                select contact;

            var selectedContact =
                selectedContactQuery.FirstOrDefault();

            if (selectedContact == null)
            {
                throw new UnauthorizedAccessException();
            }

            model.SelectedUserName = selectedContact.FullName;

            var unreadMessagesQuery =
                from message in _db.Messages
                where message.SenderUserId == contactId.Value
                      && message.RecipientUserId == userId
                      && message.ReadAt == null
                select message;

            var unreadMessages = await unreadMessagesQuery.ToListAsync();

            foreach (var message in unreadMessages)
            {
                message.ReadAt = DateTime.UtcNow;
            }

            if (unreadMessages.Count > 0)
            {
                await _db.SaveChangesAsync();
            }

            selectedContact.UnreadCount = 0;

            var totalUnreadQuery =
                from contact in contacts
                select contact.UnreadCount;

            model.TotalUnreadCount = totalUnreadQuery.Sum();

            var messagesQuery =
                from message in _db.Messages.AsNoTracking()
                where (
                    message.SenderUserId == userId
                    && message.RecipientUserId == contactId.Value
                )
                ||
                (
                    message.SenderUserId == contactId.Value
                    && message.RecipientUserId == userId
                )
                orderby message.SentAt
                select new ChatMessageViewModel
                {
                    MessageId = message.MessageId,
                    SenderUserId = message.SenderUserId,
                    RecipientUserId = message.RecipientUserId,
                    SenderName = message.SenderUser.FullName,
                    MessageText = message.MessageText,
                    SentAt = message.SentAt,
                    ReadAt = message.ReadAt,
                    IsMine = message.SenderUserId == userId
                };

            model.Messages = await messagesQuery.ToListAsync();

            return model;
        }

        public async Task SendAsync(
            int senderId,
            string role,
            SendMessageViewModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            var allowed = await AllowedContacts(senderId, role);

            if (!allowed.Contains(model.RecipientUserId))
            {
                throw new UnauthorizedAccessException();
            }

            var messageText = model.MessageText?.Trim();

            if (string.IsNullOrWhiteSpace(messageText))
            {
                throw new InvalidOperationException(
                    "Message cannot be empty.");
            }

            if (messageText.Length > 4000)
            {
                throw new InvalidOperationException(
                    "Message cannot exceed 4000 characters.");
            }

            var message = new Message
            {
                SenderUserId = senderId,
                RecipientUserId = model.RecipientUserId,
                MessageText = messageText,
                SentAt = DateTime.UtcNow
            };

            _db.Messages.Add(message);

            await _db.SaveChangesAsync();
        }

        public async Task<Dictionary<int, int>> GetUnreadCountsAsync(
            int userId,
            string role)
        {
            var allowed = await AllowedContacts(userId, role);

            var unreadCountsQuery =
                from message in _db.Messages.AsNoTracking()
                where message.RecipientUserId == userId
                      && message.ReadAt == null
                      && allowed.Contains(message.SenderUserId)
                group message by message.SenderUserId
                into messageGroup
                select new
                {
                    SenderId = messageGroup.Key,
                    Count = messageGroup.Count()
                };

            var result = await unreadCountsQuery.ToListAsync();

            var dictionaryQuery =
                from item in result
                select item;

            return dictionaryQuery.ToDictionary(
                item => item.SenderId,
                item => item.Count);
        }

        public async Task<List<ChatMessageViewModel>> GetMessagesAfterAsync(
            int userId,
            string role,
            int contactId,
            int lastMessageId)
        {
            var allowed = await AllowedContacts(userId, role);

            if (!allowed.Contains(contactId))
            {
                throw new UnauthorizedAccessException();
            }

            var messagesQuery =
                from message in _db.Messages.AsNoTracking()
                where message.MessageId > lastMessageId
                      && (
                          (
                              message.SenderUserId == contactId
                              && message.RecipientUserId == userId
                          )
                          ||
                          (
                              message.SenderUserId == userId
                              && message.RecipientUserId == contactId
                          )
                      )
                orderby message.SentAt
                select new ChatMessageViewModel
                {
                    MessageId = message.MessageId,
                    SenderUserId = message.SenderUserId,
                    RecipientUserId = message.RecipientUserId,
                    SenderName = message.SenderUser.FullName,
                    MessageText = message.MessageText,
                    SentAt = message.SentAt,
                    ReadAt = message.ReadAt,
                    IsMine = message.SenderUserId == userId
                };

            var messages = await messagesQuery.ToListAsync();

            var unreadMessagesQuery =
                from message in _db.Messages
                where message.SenderUserId == contactId
                      && message.RecipientUserId == userId
                      && message.ReadAt == null
                select message;

            var unreadMessages = await unreadMessagesQuery.ToListAsync();

            foreach (var message in unreadMessages)
            {
                message.ReadAt = DateTime.UtcNow;
            }

            if (unreadMessages.Count > 0)
            {
                await _db.SaveChangesAsync();
            }

            return messages;
        }
    }
}
