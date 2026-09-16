namespace SecurityMasterclass.WebUI.Models
{
    public class OutboxMessageViewModel
    {
        public int MessageId { get; set; }

        public string ReceiverUserName { get; set; }

        public string Subject { get; set; }

        public DateTime SentDate { get; set; }

        public bool IsRead { get; set; }

        public  bool IsStarred { get; set; }
    }
}