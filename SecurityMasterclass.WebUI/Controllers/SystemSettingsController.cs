using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Models;

namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SystemSettingsController : Controller
    {
        private readonly Context _context;


        public SystemSettingsController(Context context)
        {
            _context = context;
        }


        // =====================================================
        // SYSTEM SETTINGS
        // =====================================================

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        // =====================================================
        // GENERAL SETTINGS - GET
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> General()
        {
            var setting =
                await _context.SystemSettings
                    .OrderBy(x => x.SystemSettingId)
                    .FirstOrDefaultAsync();


            // Henüz veritabanında ayar kaydı yoksa
            // varsayılan değerlerle ekranı aç.
            if (setting == null)
            {
                var defaultModel =
                    new SystemSettingViewModel
                    {
                        PlatformName =
                            "SecurityMasterclass",

                        PlatformDescription =
                            "Secure Workspace",

                        TimeZone =
                            "Europe/Istanbul",

                        AllowUserRegistration =
                            true,

                        RequireEmailConfirmation =
                            true,

                        MaintenanceMode =
                            false
                    };


                return View(defaultModel);
            }


            var model =
                new SystemSettingViewModel
                {
                    SystemSettingId =
                        setting.SystemSettingId,

                    PlatformName =
                        setting.PlatformName,

                    PlatformDescription =
                        setting.PlatformDescription,

                    SupportEmail =
                        setting.SupportEmail,

                    TimeZone =
                        setting.TimeZone,

                    AllowUserRegistration =
                        setting.AllowUserRegistration,

                    RequireEmailConfirmation =
                        setting.RequireEmailConfirmation,

                    MaintenanceMode =
                        setting.MaintenanceMode
                };


            return View(model);
        }


        // =====================================================
        // GENERAL SETTINGS - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> General(
            SystemSettingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var setting =
                await _context.SystemSettings
                    .OrderBy(x => x.SystemSettingId)
                    .FirstOrDefaultAsync();


            // =================================================
            // FIRST SETTINGS RECORD
            // =================================================

            if (setting == null)
            {
                setting =
                    new SystemSetting
                    {
                        PlatformName =
                            model.PlatformName.Trim(),

                        PlatformDescription =
                            model.PlatformDescription.Trim(),

                        SupportEmail =
                            string.IsNullOrWhiteSpace(model.SupportEmail)
                                ? null
                                : model.SupportEmail.Trim(),

                        TimeZone =
                            model.TimeZone,

                        AllowUserRegistration =
                            model.AllowUserRegistration,

                        RequireEmailConfirmation =
                            model.RequireEmailConfirmation,

                        MaintenanceMode =
                            model.MaintenanceMode,

                        UpdatedDate =
                            DateTime.Now
                    };


                _context.SystemSettings.Add(setting);
            }

            // =================================================
            // UPDATE EXISTING SETTINGS
            // =================================================

            else
            {
                setting.PlatformName =
                    model.PlatformName.Trim();

                setting.PlatformDescription =
                    model.PlatformDescription.Trim();

                setting.SupportEmail =
                    string.IsNullOrWhiteSpace(model.SupportEmail)
                        ? null
                        : model.SupportEmail.Trim();

                setting.TimeZone =
                    model.TimeZone;

                setting.AllowUserRegistration =
                    model.AllowUserRegistration;

                setting.RequireEmailConfirmation =
                    model.RequireEmailConfirmation;

                setting.MaintenanceMode =
                    model.MaintenanceMode;

                setting.UpdatedDate =
                    DateTime.Now;
            }


            await _context.SaveChangesAsync();


            TempData["SuccessMessage"] =
                "Genel sistem ayarları başarıyla güncellendi.";


            return RedirectToAction(
                nameof(General)
            );
        }

        // =====================================================
        // SECURITY SETTINGS
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Security()
        {
            var setting =
                await _context.SecuritySettings
                    .AsNoTracking()
                    .OrderBy(x => x.SecuritySettingId)
                    .FirstOrDefaultAsync();


            if (setting == null)
            {
                var defaultModel =
                    new SecuritySettingViewModel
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


                return View(defaultModel);
            }


            var model =
                new SecuritySettingViewModel
                {
                    MinimumPasswordLength =
                        setting.MinimumPasswordLength,

                    RequireUppercase =
                        setting.RequireUppercase,

                    RequireLowercase =
                        setting.RequireLowercase,

                    RequireDigit =
                        setting.RequireDigit,

                    RequireSpecialCharacter =
                        setting.RequireSpecialCharacter,

                    MaxFailedAccessAttempts =
                        setting.MaxFailedAccessAttempts,

                    LockoutMinutes =
                        setting.LockoutMinutes,

                    LockoutAllowedForNewUsers =
                        setting.LockoutAllowedForNewUsers,

                    RequireConfirmedEmail =
                        setting.RequireConfirmedEmail,

                    RequireUniqueEmail =
                        setting.RequireUniqueEmail,

                    SecurityStampValidationMinutes =
                        setting.SecurityStampValidationMinutes
                };


            return View(model);
        }

        // =====================================================
        // SECURITY SETTINGS - SAVE
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Security(
            SecuritySettingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var setting =
                await _context.SecuritySettings
                    .OrderBy(x => x.SecuritySettingId)
                    .FirstOrDefaultAsync();


            // =====================================================
            // FIRST RECORD
            // =====================================================

            if (setting == null)
            {
                setting =
                    new SecuritySetting
                    {
                        MinimumPasswordLength =
                            model.MinimumPasswordLength,

                        RequireUppercase =
                            model.RequireUppercase,

                        RequireLowercase =
                            model.RequireLowercase,

                        RequireDigit =
                            model.RequireDigit,

                        RequireSpecialCharacter =
                            model.RequireSpecialCharacter,

                        MaxFailedAccessAttempts =
                            model.MaxFailedAccessAttempts,

                        LockoutMinutes =
                            model.LockoutMinutes,

                        LockoutAllowedForNewUsers =
                            model.LockoutAllowedForNewUsers,

                        RequireConfirmedEmail =
                            model.RequireConfirmedEmail,

                        RequireUniqueEmail =
                            model.RequireUniqueEmail,

                        SecurityStampValidationMinutes =
                            model.SecurityStampValidationMinutes,

                        UpdatedDate =
                            DateTime.Now
                    };


                _context.SecuritySettings.Add(setting);
            }

            // =====================================================
            // UPDATE EXISTING RECORD
            // =====================================================

            else
            {
                setting.MinimumPasswordLength =
                    model.MinimumPasswordLength;

                setting.RequireUppercase =
                    model.RequireUppercase;

                setting.RequireLowercase =
                    model.RequireLowercase;

                setting.RequireDigit =
                    model.RequireDigit;

                setting.RequireSpecialCharacter =
                    model.RequireSpecialCharacter;

                setting.MaxFailedAccessAttempts =
                    model.MaxFailedAccessAttempts;

                setting.LockoutMinutes =
                    model.LockoutMinutes;

                setting.LockoutAllowedForNewUsers =
                    model.LockoutAllowedForNewUsers;

                setting.RequireConfirmedEmail =
                    model.RequireConfirmedEmail;

                setting.RequireUniqueEmail =
                    model.RequireUniqueEmail;

                setting.SecurityStampValidationMinutes =
                    model.SecurityStampValidationMinutes;

                setting.UpdatedDate =
                    DateTime.Now;
            }


            await _context.SaveChangesAsync();


            TempData["SuccessMessage"] =
                "Güvenlik ayarları başarıyla güncellendi.";


            return RedirectToAction(nameof(Security));
        }


    }
}