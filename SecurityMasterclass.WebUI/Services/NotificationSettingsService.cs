using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public class NotificationSettingsService
        : INotificationSettingsService
    {
        private readonly Context _context;

        public NotificationSettingsService(
            Context context)
        {
            _context = context;
        }


        public async Task<NotificationSetting> GetSettingsAsync()
        {
            var setting =
                await _context.NotificationSettings
                    .AsNoTracking()
                    .OrderBy(x => x.NotificationSettingId)
                    .FirstOrDefaultAsync();

            return setting
                ?? new NotificationSetting
                {
                    EnableInAppNotifications = true,
                    EnableEmailNotifications = true,
                    EnableSecurityNotifications = true,
                    EnableMessageNotifications = true,
                    EnableSystemNotifications = true
                };
        }
    }
}