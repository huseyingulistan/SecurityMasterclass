using Microsoft.AspNetCore.Identity;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public class DynamicPasswordValidator
        : IPasswordValidator<AppUser>
    {
        private readonly ISecuritySettingsService
            _securitySettingsService;


        public DynamicPasswordValidator(
            ISecuritySettingsService securitySettingsService)
        {
            _securitySettingsService =
                securitySettingsService;
        }


        public async Task<IdentityResult> ValidateAsync(
            UserManager<AppUser> manager,
            AppUser user,
            string? password)
        {
            var settings =
                await _securitySettingsService.GetAsync();


            var errors =
                new List<IdentityError>();


            // =====================================================
            // EMPTY PASSWORD
            // =====================================================

            if (string.IsNullOrWhiteSpace(password))
            {
                errors.Add(
                    manager.ErrorDescriber.PasswordTooShort(
                        settings.MinimumPasswordLength
                    )
                );

                return IdentityResult.Failed(
                    errors.ToArray()
                );
            }


            // =====================================================
            // MINIMUM LENGTH
            // =====================================================

            if (password.Length <
                settings.MinimumPasswordLength)
            {
                errors.Add(
                    manager.ErrorDescriber.PasswordTooShort(
                        settings.MinimumPasswordLength
                    )
                );
            }


            // =====================================================
            // UPPERCASE
            // =====================================================

            if (
                settings.RequireUppercase &&
                !password.Any(char.IsUpper)
            )
            {
                errors.Add(
                    manager.ErrorDescriber
                        .PasswordRequiresUpper()
                );
            }


            // =====================================================
            // LOWERCASE
            // =====================================================

            if (
                settings.RequireLowercase &&
                !password.Any(char.IsLower)
            )
            {
                errors.Add(
                    manager.ErrorDescriber
                        .PasswordRequiresLower()
                );
            }


            // =====================================================
            // DIGIT
            // =====================================================

            if (
                settings.RequireDigit &&
                !password.Any(char.IsDigit)
            )
            {
                errors.Add(
                    manager.ErrorDescriber
                        .PasswordRequiresDigit()
                );
            }


            // =====================================================
            // SPECIAL CHARACTER
            // =====================================================

            if (
                settings.RequireSpecialCharacter &&
                password.All(char.IsLetterOrDigit)
            )
            {
                errors.Add(
                    manager.ErrorDescriber
                        .PasswordRequiresNonAlphanumeric()
                );
            }


            // =====================================================
            // RESULT
            // =====================================================

            if (errors.Count > 0)
            {
                return IdentityResult.Failed(
                    errors.ToArray()
                );
            }


            return IdentityResult.Success;
        }
    }
}