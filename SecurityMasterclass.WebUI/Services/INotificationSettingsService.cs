using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public interface INotificationSettingsService
    {
        Task<NotificationSetting> GetSettingsAsync();
    }
}