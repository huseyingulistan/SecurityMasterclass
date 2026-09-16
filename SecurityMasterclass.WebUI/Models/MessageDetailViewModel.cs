namespace SecurityMasterclass.WebUI.Models
{
    public class MessageDetailViewModel
    {
        public int MessageId { get; set; }

        public string SenderUserName { get; set; }

        public string Subject { get; set; }

        public string Content { get; set; }

        public DateTime SentDate { get; set; }

        public bool IsRead { get; set; }
    }
}