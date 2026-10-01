namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class EmailSetting
    {
        public int EmailSettingId { get; set; }

        public string Host { get; set; } =
            "smtp.gmail.com";

        public int Port { get; set; } =
            587;

        public string SenderEmail { get; set; } =
            string.Empty;

        public string SenderName { get; set; } =
            "SecurityMasterclass";

        public bool EnableSsl { get; set; } =
            true;

        public bool IsEnabled { get; set; } =
            true;

        public DateTime UpdatedDate { get; set; } =
            DateTime.Now;
    }
}