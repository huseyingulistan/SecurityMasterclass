using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public class NotificationService
        : INotificationService
    {
        private readonly Context _context;
        private readonly INotificationSettingsService
            _notificationSettingsService;

        public NotificationService(
            Context context,
            INotificationSettingsService notificationSettingsService)
        {
            _context = context;
            _notificationSettingsService =
                notificationSettingsService;
        }


        public async Task CreateAsync(
            string userId,
            string title,
            string message,
            string type = "System",
            string? targetUrl = null)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }


            var settings =
                await _notificationSettingsService
                    .GetSettingsAsync();


            // =====================================================
            // UYGULAMA İÇİ BİLDİRİMLER KAPALIYSA
            // =====================================================

            if (!settings.EnableInAppNotifications)
            {
                return;
            }


            // =====================================================
            // BİLDİRİM TÜRÜ KONTROLÜ
            // =====================================================

            if (type.Equals(
                    "System",
                    StringComparison.OrdinalIgnoreCase) &&
                !settings.EnableSystemNotifications)
            {
                return;
            }


            if (type.Equals(
                    "Security",
                    StringComparison.OrdinalIgnoreCase) &&
                !settings.EnableSecurityNotifications)
            {
                return;
            }


            if (type.Equals(
                    "Message",
                    StringComparison.OrdinalIgnoreCase) &&
                !settings.EnableMessageNotifications)
            {
                return;
            }


            // =====================================================
            // NOTIFICATION
            // =====================================================

            var notification =
                new Notification
                {
                    UserId =
                        userId,

                    Title =
                        title,

                    Message =
                        message,

                    Type =
                        type,

                    TargetUrl =
                        targetUrl,

                    IsRead =
                        false,

                    CreatedDate =
                        DateTime.Now
                };


            _context.Notifications.Add(
                notification
            );

            await _context.SaveChangesAsync();
        }
    }
}