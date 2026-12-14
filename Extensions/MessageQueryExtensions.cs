using IdentityEmail.Entities;

namespace IdentityEmail.Extensions
{
    public static class MessageQueryExtensions
    {
        public static IQueryable<Message> InboxOf(this IQueryable<Message> query, string email)
            => query.Where(x => x.ReceiverEmail == email && !x.IsDraft && !x.IsDeletedByReceiver);

        public static IQueryable<Message> SentOf(this IQueryable<Message> query, string email)
            => query.Where(x => x.SenderEmail == email && !x.IsDraft && !x.IsDeletedBySender);

        public static IQueryable<Message> UnreadOf(this IQueryable<Message> query, string email)
            => query.InboxOf(email).Where(x => !x.IsRead);

        public static IQueryable<Message> DraftsOf(this IQueryable<Message> query, string email)
            => query.Where(x => x.SenderEmail == email && x.IsDraft);

        public static IQueryable<Message> StarredOf(this IQueryable<Message> query, string email)
            => query.Where(x =>
                (x.ReceiverEmail == email && x.IsStarredByReceiver && !x.IsDeletedByReceiver)
             || (x.SenderEmail == email && x.IsStarredBySender && !x.IsDeletedBySender));

        public static IQueryable<Message> TrashOf(this IQueryable<Message> query, string email)
            => query.Where(x =>
                (x.ReceiverEmail == email && x.IsDeletedByReceiver && !x.IsPermanentlyDeletedByReceiver)
             || (x.SenderEmail == email && x.IsDeletedBySender && !x.IsPermanentlyDeletedBySender));

        public static IQueryable<Message> OwnedBy(this IQueryable<Message> query, string email)
            => query.Where(x => x.SenderEmail == email || x.ReceiverEmail == email);
    }
}