using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public interface IDynamicLockoutService
    {
        Task<bool> IsLockedOutAsync(AppUser user);

        Task RegisterFailedAttemptAsync(AppUser user);

        Task ResetFailedAttemptsAsync(AppUser user);
    }
}