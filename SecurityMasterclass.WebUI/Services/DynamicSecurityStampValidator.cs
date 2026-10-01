using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public class DynamicSecurityStampValidator
        : SecurityStampValidator<AppUser>
    {
        private readonly ISecuritySettingsService
            _securitySettingsService;

        public DynamicSecurityStampValidator(
            IOptions<SecurityStampValidatorOptions> options,
            SignInManager<AppUser> signInManager,
            ILoggerFactory loggerFactory,
            ISecuritySettingsService securitySettingsService)
            : base(
                options,
                signInManager,
                loggerFactory)
        {
            _securitySettingsService =
                securitySettingsService;
        }


        public override async Task ValidateAsync(
            CookieValidatePrincipalContext context)
        {
            var settings =
                await _securitySettingsService.GetAsync();

            var validationInterval =
                TimeSpan.FromMinutes(
                    settings.SecurityStampValidationMinutes
                );


            var currentUtc =
                TimeProvider.GetUtcNow();

            var issuedUtc =
                context.Properties.IssuedUtc;


            var validate =
                issuedUtc == null;


            if (issuedUtc != null)
            {
                var timeElapsed =
                    currentUtc.Subtract(
                        issuedUtc.Value
                    );

                validate =
                    timeElapsed >
                    validationInterval;
            }


            if (!validate)
            {
                return;
            }


            var user =
                await VerifySecurityStamp(
                    context.Principal
                );


            if (user != null)
            {
                await SecurityStampVerified(
                    user,
                    context
                );

                return;
            }


            Logger.LogDebug(
                "Dynamic security stamp validation failed. Cookie rejected."
            );


            context.RejectPrincipal();


            await SignInManager.SignOutAsync();


            await SignInManager.Context.SignOutAsync(
                IdentityConstants
                    .TwoFactorRememberMeScheme
            );
        }
    }
}