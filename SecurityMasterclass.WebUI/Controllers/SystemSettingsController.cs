using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Models;
using SecurityMasterclass.WebUI.Services;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Claims;


namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SystemSettingsController : Controller
    {
        private readonly Context _context;
        private readonly INotificationService _notificationService;

        public SystemSettingsController(
            Context context,
            INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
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

            var currentUserId =
    User.FindFirstValue(
        ClaimTypes.NameIdentifier
    );

            if (!string.IsNullOrWhiteSpace(currentUserId))
            {
                await _notificationService.CreateAsync(
                    currentUserId,
                    "Sistem ayarları güncellendi",
                    "Genel sistem ayarları başarıyla güncellendi.",
                    "System",
                    "/SystemSettings/General"
                );
            }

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

        // =========================================================
        // EMAIL SETTINGS - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Email()
        {
            var setting =
                await _context.EmailSettings
                    .OrderBy(x => x.EmailSettingId)
                    .FirstOrDefaultAsync();

            var model =
                setting == null
                    ? new EmailSettingViewModel()
                    : new EmailSettingViewModel
                    {
                        Host = setting.Host,
                        Port = setting.Port,
                        SenderEmail = setting.SenderEmail,
                        SenderName = setting.SenderName,
                        EnableSsl = setting.EnableSsl,
                        IsEnabled = setting.IsEnabled
                    };

            return View(model);
        }


        // =========================================================
        // EMAIL SETTINGS - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Email(
            EmailSettingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var setting =
                await _context.EmailSettings
                    .OrderBy(x => x.EmailSettingId)
                    .FirstOrDefaultAsync();

            if (setting == null)
            {
                setting = new EmailSetting
                {
                    Host = model.Host.Trim(),
                    Port = model.Port,
                    SenderEmail = model.SenderEmail.Trim(),
                    SenderName = model.SenderName.Trim(),
                    EnableSsl = model.EnableSsl,
                    IsEnabled = model.IsEnabled,
                    UpdatedDate = DateTime.Now
                };

                _context.EmailSettings.Add(setting);
            }
            else
            {
                setting.Host = model.Host.Trim();
                setting.Port = model.Port;
                setting.SenderEmail = model.SenderEmail.Trim();
                setting.SenderName = model.SenderName.Trim();
                setting.EnableSsl = model.EnableSsl;
                setting.IsEnabled = model.IsEnabled;
                setting.UpdatedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            TempData["EmailSettingsSuccess"] =
                "E-posta ayarları başarıyla güncellendi.";

            return RedirectToAction(nameof(Email));
        }

        // =========================================================
        // NOTIFICATION SETTINGS
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Notification()
        {
            var setting =
                await _context.NotificationSettings
                    .AsNoTracking()
                    .OrderBy(x => x.NotificationSettingId)
                    .FirstOrDefaultAsync();

            var model =
                new NotificationSettingViewModel
                {
                    EnableInAppNotifications =
                        setting?.EnableInAppNotifications
                        ?? true,

                    EnableEmailNotifications =
                        setting?.EnableEmailNotifications
                        ?? true,

                    EnableSecurityNotifications =
                        setting?.EnableSecurityNotifications
                        ?? true,

                    EnableMessageNotifications =
                        setting?.EnableMessageNotifications
                        ?? true,

                    EnableSystemNotifications =
                        setting?.EnableSystemNotifications
                        ?? true
                };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Notification(
    NotificationSettingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var setting =
                await _context.NotificationSettings
                    .OrderBy(x => x.NotificationSettingId)
                    .FirstOrDefaultAsync();

            if (setting == null)
            {
                setting =
                    new NotificationSetting
                    {
                        EnableInAppNotifications =
                            model.EnableInAppNotifications,

                        EnableEmailNotifications =
                            model.EnableEmailNotifications,

                        EnableSecurityNotifications =
                            model.EnableSecurityNotifications,

                        EnableMessageNotifications =
                            model.EnableMessageNotifications,

                        EnableSystemNotifications =
                            model.EnableSystemNotifications,

                        UpdatedDate =
                            DateTime.Now
                    };

                _context.NotificationSettings.Add(setting);
            }
            else
            {
                setting.EnableInAppNotifications =
                    model.EnableInAppNotifications;

                setting.EnableEmailNotifications =
                    model.EnableEmailNotifications;

                setting.EnableSecurityNotifications =
                    model.EnableSecurityNotifications;

                setting.EnableMessageNotifications =
                    model.EnableMessageNotifications;

                setting.EnableSystemNotifications =
                    model.EnableSystemNotifications;

                setting.UpdatedDate =
                    DateTime.Now;
            }

            await _context.SaveChangesAsync();

            TempData["NotificationSettingsSuccess"] =
                "Bildirim ayarları başarıyla güncellendi.";

            return RedirectToAction(nameof(Notification));
        }


        [HttpGet]
        public async Task<IActionResult> SystemInformation()
        {
            var databaseStatus = "Bağlantı Yok";
            var databaseName = "-";

            try
            {
                var canConnect =
                    await _context.Database.CanConnectAsync();

                databaseStatus =
                    canConnect
                        ? "Bağlantı Aktif"
                        : "Bağlantı Yok";

                databaseName =
                    _context.Database
                        .GetDbConnection()
                        .Database;
            }
            catch
            {
                databaseStatus =
                    "Bağlantı Hatası";
            }


            var version =
                Assembly
                    .GetEntryAssembly()?
                    .GetName()
                    .Version?
                    .ToString()
                ?? "-";


            var environmentName =
                Environment.GetEnvironmentVariable(
                    "ASPNETCORE_ENVIRONMENT"
                )
                ?? Environment.GetEnvironmentVariable(
                    "DOTNET_ENVIRONMENT"
                )
                ?? "Production";


            var model =
                new SystemInformationViewModel
                {
                    ApplicationName =
                        "SecurityMasterclass",

                    ApplicationVersion =
                        version,

                    EnvironmentName =
                        environmentName,

                    FrameworkVersion =
                        RuntimeInformation.FrameworkDescription,

                    OperatingSystem =
                        RuntimeInformation.OSDescription,

                    MachineName =
                        Environment.MachineName,

                    DatabaseStatus =
                        databaseStatus,

                    DatabaseName =
                        databaseName,

                    ServerTime =
                        DateTime.Now
                };


            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Maintenance()
        {
            // =========================================================
            // GENERAL SETTINGS
            // =========================================================

            var systemSetting =
                await _context.SystemSettings
                    .AsNoTracking()
                    .OrderBy(x => x.SystemSettingId)
                    .FirstOrDefaultAsync();


            // =========================================================
            // EMAIL SETTINGS
            // =========================================================

            var emailSetting =
                await _context.EmailSettings
                    .AsNoTracking()
                    .OrderBy(x => x.EmailSettingId)
                    .FirstOrDefaultAsync();


            // =========================================================
            // DATABASE HEALTH
            // =========================================================

            var databaseHealthy = false;

            try
            {
                databaseHealthy =
                    await _context.Database
                        .CanConnectAsync();
            }
            catch
            {
                databaseHealthy = false;
            }


            // =========================================================
            // ENVIRONMENT
            // =========================================================

            var environmentName =
                Environment.GetEnvironmentVariable(
                    "ASPNETCORE_ENVIRONMENT"
                )
                ?? Environment.GetEnvironmentVariable(
                    "DOTNET_ENVIRONMENT"
                )
                ?? "Production";


            // =========================================================
            // VIEW MODEL
            // =========================================================

            var model =
                new MaintenanceViewModel
                {
                    MaintenanceMode =
                        systemSetting?.MaintenanceMode
                        ?? false,

                    DatabaseHealthy =
                        databaseHealthy,

                    EmailSystemEnabled =
                        emailSetting?.IsEnabled
                        ?? true,

                    EnvironmentName =
                        environmentName,

                    CheckedDate =
                        DateTime.Now
                };


            return View(model);
        }


    }
}