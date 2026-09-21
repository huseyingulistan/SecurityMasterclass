namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class Message
    {
        public int MessageId { get; set; }

        // Mesajın ait olduğu firma / tenant
        public string CompanyId { get; set; } = string.Empty;

        public Company Company { get; set; } = null!;

        public string SenderId { get; set; }

        public string ReceiverId { get; set; }

        public string Subject { get; set; }

        public string Content { get; set; }

        public DateTime SentDate { get; set; }

        public bool IsRead { get; set; }

        public bool IsDeletedBySender { get; set; }

        public bool IsDeletedByReceiver { get; set; }

        public bool IsStarredBySender { get; set; }

        public bool IsStarredByReceiver { get; set; }
    }
}