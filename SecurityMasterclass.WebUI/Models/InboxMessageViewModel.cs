namespace SecurityMasterclass.WebUI.Models
{
    public class InboxMessageViewModel
    {
        public int MessageId { get; set; }

        public string SenderUserName { get; set; }

        public string Subject { get; set; }

        public DateTime SentDate { get; set; }

        public bool IsRead { get; set; }

        public bool IsStarred { get; set; }
    }
}