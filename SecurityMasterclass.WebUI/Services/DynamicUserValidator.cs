using Microsoft.AspNetCore.Identity;
using SecurityMasterclass.EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;

namespace SecurityMasterclass.WebUI.Services
{
    public class DynamicUserValidator
        : IUserValidator<AppUser>
    {
        private readonly ISecuritySettingsService
            _securitySettingsService;

        public DynamicUserValidator(
            ISecuritySettingsService securitySettingsService)
        {
            _securitySettingsService =
                securitySettingsService;
        }


        public async Task<IdentityResult> ValidateAsync(
            UserManager<AppUser> manager,
            AppUser user)
        {
            var settings =
                await _securitySettingsService.GetAsync();


            // Benzersiz e-posta kapalıysa
            // burada ek bir kontrol yapmıyoruz.
            if (!settings.RequireUniqueEmail)
            {
                return IdentityResult.Success;
            }


            if (string.IsNullOrWhiteSpace(user.Email))
            {
                return IdentityResult.Success;
            }


            var normalizedEmail =
     manager.NormalizeEmail(user.Email);

            var emailExists =
                await manager.Users.AnyAsync(x =>
                    x.NormalizedEmail == normalizedEmail &&
                    x.Id != user.Id
                );

            if (emailExists)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "DuplicateEmail",
                        Description =
                            "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor."
                    }
                );
            }


            return IdentityResult.Success;
        }
    }
}