namespace SecurityMasterclass.WebUI.Models
{
    public class StarredMessageViewModel
    {
        public int MessageId { get; set; }

        public string OtherUserName { get; set; }

        public string Subject { get; set; }

        public DateTime SentDate { get; set; }

        public bool IsRead { get; set; }

        public string MessageType { get; set; }
    }
}