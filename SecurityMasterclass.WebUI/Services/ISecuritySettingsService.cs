using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public interface ISecuritySettingsService
    {
        Task<SecuritySetting> GetAsync();
    }
}