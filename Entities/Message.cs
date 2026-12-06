
namespace IdentityEmail.Entities
{
    public class Message
    {
        public int MessageId { get; set; }
        public string? ReceiverEmail { get; set; }
        public string SenderEmail { get; set; }
        public string? Subject { get; set; }
        public DateTime SendDate { get; set; }
        public string? MessageDetail { get; set; }
        public bool IsRead { get; set; }
        public bool IsDraft { get; set; }
        public bool IsStarredBySender { get; set; }
        public bool IsStarredByReceiver { get; set; }
        public bool IsDeletedBySender { get; set; }
        public bool IsDeletedByReceiver { get; set; }
        public bool IsPermanentlyDeletedBySender { get; set; }
        public bool IsPermanentlyDeletedByReceiver { get; set; }
        public int? SenderCategoryId { get; set; }
        public Category? SenderCategory { get; set; }
        public int? ReceiverCategoryId { get; set; }
        public Category? ReceiverCategory { get; set; }


    }
}