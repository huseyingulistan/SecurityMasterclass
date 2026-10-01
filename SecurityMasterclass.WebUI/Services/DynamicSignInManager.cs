using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Services
{
    public class DynamicSignInManager : SignInManager<AppUser>
    {
        private readonly ISecuritySettingsService
            _securitySettingsService;

        public DynamicSignInManager(
            UserManager<AppUser> userManager,
            IHttpContextAccessor contextAccessor,
            IUserClaimsPrincipalFactory<AppUser> claimsFactory,
            IOptions<IdentityOptions> optionsAccessor,
            ILogger<SignInManager<AppUser>> logger,
            IAuthenticationSchemeProvider schemes,
            IUserConfirmation<AppUser> confirmation,
            ISecuritySettingsService securitySettingsService)
            : base(
                userManager,
                contextAccessor,
                claimsFactory,
                optionsAccessor,
                logger,
                schemes,
                confirmation)
        {
            _securitySettingsService =
                securitySettingsService;
        }


        public override async Task<bool> CanSignInAsync(
            AppUser user)
        {
            var settings =
                await _securitySettingsService.GetAsync();


            if (
                settings.RequireConfirmedEmail &&
                !await UserManager.IsEmailConfirmedAsync(user)
            )
            {
                return false;
            }


            return await base.CanSignInAsync(user);
        }
    }
}