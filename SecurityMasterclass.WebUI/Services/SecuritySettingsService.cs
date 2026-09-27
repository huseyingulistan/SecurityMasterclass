using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public class SecuritySettingsService : ISecuritySettingsService
    {
        private readonly Context _context;


        public SecuritySettingsService(Context context)
        {
            _context = context;
        }


        public async Task<SecuritySetting> GetAsync()
        {
            var setting =
                await _context.SecuritySettings
                    .AsNoTracking()
                    .OrderBy(x => x.SecuritySettingId)
                    .FirstOrDefaultAsync();


            if (setting != null)
            {
                return setting;
            }


            return new SecuritySetting
            {
                MinimumPasswordLength = 8,

                RequireUppercase = true,
                RequireLowercase = true,
                RequireDigit = true,
                RequireSpecialCharacter = true,

                MaxFailedAccessAttempts = 5,
                LockoutMinutes = 15,
                LockoutAllowedForNewUsers = true,

                RequireConfirmedEmail = true,
                RequireUniqueEmail = true,

                SecurityStampValidationMinutes = 1
            };
        }
    }
}