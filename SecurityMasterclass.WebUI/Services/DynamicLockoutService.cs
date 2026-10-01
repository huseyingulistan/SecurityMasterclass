using Microsoft.AspNetCore.Identity;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public class DynamicLockoutService
        : IDynamicLockoutService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ISecuritySettingsService _securitySettingsService;


        public DynamicLockoutService(
            UserManager<AppUser> userManager,
            ISecuritySettingsService securitySettingsService)
        {
            _userManager = userManager;
            _securitySettingsService = securitySettingsService;
        }


        // =====================================================
        // IS USER LOCKED?
        // =====================================================

        public async Task<bool> IsLockedOutAsync(
            AppUser user)
        {
            return await _userManager
                .IsLockedOutAsync(user);
        }


        // =====================================================
        // FAILED LOGIN ATTEMPT
        // =====================================================

        public async Task RegisterFailedAttemptAsync(
            AppUser user)
        {
            var settings =
                await _securitySettingsService.GetAsync();


            // Kullanıcı için lockout kapalıysa işlem yapma.
            if (!user.LockoutEnabled)
            {
                return;
            }


            user.AccessFailedCount++;


            // =================================================
            // LIMIT REACHED
            // =================================================

            if (
                user.AccessFailedCount >=
                settings.MaxFailedAccessAttempts
            )
            {
                user.LockoutEnd =
                    DateTimeOffset.UtcNow.AddMinutes(
                        settings.LockoutMinutes
                    );


                // Yeni kilit dönemi için sayacı sıfırla.
                user.AccessFailedCount = 0;
            }


            await _userManager.UpdateAsync(user);
        }


        // =====================================================
        // RESET FAILED ATTEMPTS
        // =====================================================

        public async Task ResetFailedAttemptsAsync(
            AppUser user)
        {
            if (user.AccessFailedCount == 0)
            {
                return;
            }


            user.AccessFailedCount = 0;

            await _userManager.UpdateAsync(user);
        }
    }
}