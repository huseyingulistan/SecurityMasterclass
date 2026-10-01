namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class NotificationSetting
    {
        public int NotificationSettingId { get; set; }

        // Uygulama içi bildirimler
        public bool EnableInAppNotifications { get; set; } = true;

        // E-posta ile gönderilecek bildirimler
        public bool EnableEmailNotifications { get; set; } = true;

        // Güvenlik olayları
        public bool EnableSecurityNotifications { get; set; } = true;

        // Mesaj bildirimleri
        public bool EnableMessageNotifications { get; set; } = true;

        // Sistem / yönetim bildirimleri
        public bool EnableSystemNotifications { get; set; } = true;

        public DateTime UpdatedDate { get; set; } = DateTime.Now;
    }
}