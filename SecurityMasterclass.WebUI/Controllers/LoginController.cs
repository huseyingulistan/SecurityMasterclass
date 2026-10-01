using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Models;
using SecurityMasterclass.WebUI.Services;

namespace SecurityMasterclass.WebUI.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly Context _context;
        private readonly IDynamicLockoutService _dynamicLockoutService;
        private readonly INotificationSettingsService _notificationSettingsService;
        private readonly INotificationService _notificationService;

        public LoginController(
       SignInManager<AppUser> signInManager,
       UserManager<AppUser> userManager,
       IEmailService emailService,
       IDynamicLockoutService dynamicLockoutService,
       Context context,
       INotificationSettingsService notificationSettingsService,
       INotificationService notificationService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _emailService = emailService;
            _dynamicLockoutService = dynamicLockoutService;
            _context = context;
            _notificationSettingsService = notificationSettingsService;
            _notificationService = notificationService;
        }

        // =========================================================
        // LOGIN - GET
        // =========================================================

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("AuthPolicy")]
        public async Task<IActionResult> Index(
     LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UserName) ||
                string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcı adı ve şifre boş bırakılamaz."
                );

                return View(model);
            }


            var userName =
                model.UserName.Trim();


            // =====================================================
            // KULLANICI AKTİF Mİ?
            // =====================================================

            var loginUser =
                await _userManager.FindByNameAsync(
                    userName
                );


            if (loginUser != null &&
                !loginUser.IsActive)
            {
                var inactiveAuditLog =
                    new AuditLog
                    {
                        UserId =
                            loginUser.Id,

                        UserName =
                            loginUser.UserName
                            ?? string.Empty,

                        Action =
                            "LoginBlockedInactive",

                        ControllerName =
                            "Login",

                        IpAddress =
                            HttpContext.Connection
                                .RemoteIpAddress?
                                .ToString()
                            ?? "Unknown",

                        CreatedDate =
                            DateTime.Now,

                        IsSuccess =
                            false,

                        Description =
                            "Pasif kullanıcı hesabı ile giriş denemesi engellendi."
                    };


                _context.AuditLogs.Add(
                    inactiveAuditLog
                );

                await _context.SaveChangesAsync();


                ModelState.AddModelError(
                    string.Empty,
                    "Bu kullanıcı hesabı pasif durumdadır. Sistem yöneticinizle iletişime geçin."
                );


                return View(model);
            }


            // =====================================================
            // PASSWORD SIGN IN
            // =====================================================

            var result =
                await _signInManager.PasswordSignInAsync(
                    userName,
                    model.Password,
                    isPersistent: false,
                    lockoutOnFailure: false
                );


            // =====================================================
            // BAŞARILI GİRİŞ
            // =====================================================

            if (result.Succeeded)
            {
                var user =
                    loginUser
                    ?? await _userManager
                        .FindByNameAsync(
                            userName
                        );


                if (user != null)
                {
                    await _dynamicLockoutService
                        .ResetFailedAttemptsAsync(user);


                    var auditLog =
                        new AuditLog
                        {
                            UserId =
                                user.Id,

                            UserName =
                                user.UserName
                                ?? string.Empty,

                            Action =
                                "LoginSuccess",

                            ControllerName =
                                "Login",

                            IpAddress =
                                HttpContext.Connection
                                    .RemoteIpAddress?
                                    .ToString()
                                ?? "Unknown",

                            CreatedDate =
                                DateTime.Now,

                            IsSuccess =
                                true,

                            Description =
                                "Kullanıcı sisteme başarıyla giriş yaptı."
                        };


                    _context.AuditLogs.Add(
                        auditLog
                    );

                    await _context.SaveChangesAsync();
                }


                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }


            // =====================================================
            // EMAIL DOĞRULANMAMIŞ
            // =====================================================

            if (result.IsNotAllowed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Giriş yapabilmek için email adresinizi doğrulamanız gerekiyor."
                );


                return View(model);
            }


            // =====================================================
            // ZATEN KİLİTLİ HESAP
            // =====================================================

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hesabınız geçici olarak kilitlenmiştir. Lütfen daha sonra tekrar deneyin."
                );


                return View(model);
            }


            // =====================================================
            // BAŞARISIZ GİRİŞ
            // =====================================================

            var failedUser =
                loginUser
                ?? await _userManager
                    .FindByNameAsync(
                        userName
                    );


            var ipAddress =
                HttpContext.Connection
                    .RemoteIpAddress?
                    .ToString()
                ?? "Unknown";


            var failedAuditLog =
                new AuditLog
                {
                    UserId =
                        failedUser?.Id
                        ?? string.Empty,

                    UserName =
                        userName,

                    Action =
                        "LoginFailed",

                    ControllerName =
                        "Login",

                    IpAddress =
                        ipAddress,

                    CreatedDate =
                        DateTime.Now,

                    IsSuccess =
                        false,

                    Description =
                        "Başarısız giriş denemesi."
                };


            _context.AuditLogs.Add(
                failedAuditLog
            );

            await _context.SaveChangesAsync();


            // =====================================================
            // DYNAMIC LOCKOUT
            // =====================================================

            if (failedUser != null)
            {
                await _dynamicLockoutService
                    .RegisterFailedAttemptAsync(failedUser);
            }


            // =====================================================
            // SON 10 DAKİKADAKİ BAŞARISIZ GİRİŞLER
            // =====================================================

            var tenMinutesAgo =
                DateTime.Now.AddMinutes(-10);


            var failedAttemptCount =
                await _context.AuditLogs
                    .CountAsync(x =>

                        x.Action ==
                        "LoginFailed"

                        && x.UserName ==
                           userName

                        && x.IpAddress ==
                           ipAddress

                        && x.CreatedDate >=
                           tenMinutesAgo
                    );


            // =====================================================
            // 5+ BAŞARISIZ GİRİŞ SECURITY EVENT
            // =====================================================

            if (failedAttemptCount >= 5)
            {
                var recentSecurityEventExists =
                    await _context.SecurityEvents
                        .AnyAsync(x =>

                            x.EventType ==
                            "RepeatedFailedLogin"

                            && x.UserName ==
                               userName

                            && x.IpAddress ==
                               ipAddress

                            && x.CreatedDate >=
                               tenMinutesAgo

                            && !x.IsResolved
                        );


                if (!recentSecurityEventExists)
                {
                    var securityEvent =
                        new SecurityEvent
                        {
                            UserId =
                                failedUser?.Id,

                            UserName =
                                userName,

                            EventType =
                                "RepeatedFailedLogin",

                            Severity =
                                "High",

                            IpAddress =
                                ipAddress,

                            RequestPath =
                                "/Login/Index",

                            Description =
                                $"Son 10 dakika içerisinde " +
                                $"{failedAttemptCount} başarısız giriş denemesi tespit edildi.",

                            CreatedDate =
                                DateTime.Now,

                            IsResolved =
                                false,

                            ResolvedDate =
                                null
                        };


                    _context.SecurityEvents.Add(
                        securityEvent
                    );

                    await _context.SaveChangesAsync();


                    // =================================================
                    // SECURITY NOTIFICATION SETTINGS
                    // =================================================

                    var notificationSettings =
                        await _notificationSettingsService
                            .GetSettingsAsync();

                    // =================================================
                    // ADMINLERE UYGULAMA İÇİ GÜVENLİK BİLDİRİMİ
                    // =================================================

                    if (notificationSettings.EnableInAppNotifications &&
                        notificationSettings.EnableSecurityNotifications)
                    {
                        var notificationAdminUsers =
                            await _userManager.GetUsersInRoleAsync(
                                "Admin"
                            );

                        foreach (var admin in notificationAdminUsers)
                        {
                            await _notificationService.CreateAsync(
                                admin.Id,
                                "Güvenlik uyarısı",
                                $"'{userName}' kullanıcısı için son 10 dakika içerisinde " +
                                $"{failedAttemptCount} başarısız giriş denemesi tespit edildi.",
                                "Security",
                                "/Admin/SecurityEvents"
                            );
                        }
                    }


                    // =================================================
                    // ADMINLERE EMAIL
                    // =================================================
                    //
                    // SecurityEvent her durumda DB'ye kaydedilir.
                    //
                    // Mail gönderilmesi için:
                    //
                    // 1) Güvenlik bildirimleri açık olmalı
                    // 2) E-posta bildirimleri açık olmalı
                    //
                    // =================================================

                    if (notificationSettings.EnableSecurityNotifications &&
                        notificationSettings.EnableEmailNotifications)
                    {
                        var adminUsers =
                            await _userManager
                                .GetUsersInRoleAsync(
                                    "Admin"
                                );


                        foreach (var admin in adminUsers)
                        {
                            if (string.IsNullOrWhiteSpace(
                                admin.Email))
                            {
                                continue;
                            }


                            await _emailService.SendEmailAsync(
                                admin.Email,
                                "⚠ Security Alert - Tekrarlanan Başarısız Giriş",
                                $@"
                        <h2>⚠ Güvenlik Uyarısı</h2>

                        <p>
                            <strong>Kullanıcı:</strong>
                            {userName}
                        </p>

                        <p>
                            <strong>Olay:</strong>
                            Tekrarlanan başarısız giriş denemesi
                        </p>

                        <p>
                            <strong>Deneme Sayısı:</strong>
                            {failedAttemptCount}
                        </p>

                        <p>
                            <strong>IP:</strong>
                            {ipAddress}
                        </p>

                        <p>
                            <strong>Seviye:</strong>
                            High
                        </p>

                        <p>
                            <strong>Zaman Aralığı:</strong>
                            Son 10 dakika
                        </p>

                        <p>
                            <strong>Tarih:</strong>
                            {securityEvent.CreatedDate}
                        </p>"
                            );
                        }
                    }
                }
            }


            // =====================================================
            // HESAP BU DENEMEDE KİLİTLENDİ Mİ?
            // =====================================================

            if (
                failedUser != null &&
                await _dynamicLockoutService
                    .IsLockedOutAsync(failedUser)
            )
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Çok fazla başarısız giriş denemesi yapıldı. Hesabınız geçici olarak kilitlendi."
                );


                return View(model);
            }


            ModelState.AddModelError(
                string.Empty,
                "Kullanıcı adı veya şifre hatalı."
            );


            return View(model);
        }





        // =========================================================
        // LOGOUT - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(
                "Index",
                "Login"
            );
        }


        // =========================================================
        // ŞİFREMİ UNUTTUM - GET
        // =========================================================

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }


        // =========================================================
        // ŞİFREMİ UNUTTUM - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("AuthPolicy")]
        public async Task<IActionResult> ForgotPassword(
     ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var email =
                model.Email.Trim();


            var normalizedEmail =
                _userManager.NormalizeEmail(email);


            var users =
                await _userManager.Users
                    .Where(x =>
                        x.NormalizedEmail == normalizedEmail)
                    .Take(2)
                    .ToListAsync();


            const string successMessage =
                "Eğer bu e-posta adresi sistemde kayıtlıysa, " +
                "şifre sıfırlama bağlantısı gönderildi.";


            // =========================================================
            // USER CHECK
            // =========================================================
            // Kullanıcı bulunamazsa veya aynı e-posta birden fazla
            // kullanıcıya aitse hesap bilgisi sızdırmıyoruz.
            // =========================================================

            if (users.Count != 1)
            {
                TempData["ForgotPasswordSuccess"] =
                    successMessage;

                return RedirectToAction(
                    nameof(ForgotPassword)
                );
            }


            var user =
                users[0];


            // =========================================================
            // EMAIL CONFIRMATION CHECK
            // =========================================================

            if (!await _userManager
                .IsEmailConfirmedAsync(user))
            {
                TempData["ForgotPasswordSuccess"] =
                    successMessage;

                return RedirectToAction(
                    nameof(ForgotPassword)
                );
            }


            // =========================================================
            // PASSWORD RESET TOKEN
            // =========================================================

            var token =
                await _userManager
                    .GeneratePasswordResetTokenAsync(
                        user
                    );


            // =========================================================
            // RESET LINK
            // =========================================================

            var resetLink =
                Url.Action(
                    "ResetPassword",
                    "Login",
                    new
                    {
                        userId = user.Id,
                        email = email,
                        token = token
                    },
                    Request.Scheme
                );


            if (string.IsNullOrWhiteSpace(
                resetLink))
            {
                TempData["ForgotPasswordSuccess"] =
                    successMessage;

                return RedirectToAction(
                    nameof(ForgotPassword)
                );
            }


            // =========================================================
            // SEND EMAIL
            // =========================================================

            await _emailService.SendEmailAsync(
                email,
                "Şifre Sıfırlama",
                $@"
        <h3>Şifre Sıfırlama</h3>

        <p>
            Şifrenizi sıfırlamak için aşağıdaki bağlantıya tıklayın:
        </p>

        <p>
            <a href='{resetLink}'>
                Şifremi Sıfırla
            </a>
        </p>"
            );


            // =========================================================
            // SUCCESS
            // =========================================================

            TempData["ForgotPasswordSuccess"] =
                successMessage;


            return RedirectToAction(
                nameof(ForgotPassword)
            );
        }


        // =========================================================
        // ŞİFRE SIFIRLAMA - GET
        // =========================================================

        [HttpGet]
        public IActionResult ResetPassword(
     string userId,
     string email,
     string token,
     bool isInvitation = false)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(token))
            {
                return BadRequest();
            }

            var model =
                new ResetPasswordViewModel
                {
                    UserId = userId,
                    Email = email,
                    Token = token,
                    IsInvitation = isInvitation
                };

            return View(model);
        }


        // =========================================================
        // ŞİFRE SIFIRLAMA - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("AuthPolicy")]
        public async Task<IActionResult> ResetPassword(
            ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            if (model.NewPassword !=
                model.ConfirmPassword)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Şifreler eşleşmiyor."
                );


                return View(model);
            }


            var user =
     await _userManager.FindByIdAsync(
         model.UserId
     );


            // Kullanıcı bilgisi dışarıya açıkça verilmez.
            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Şifre sıfırlama işlemi gerçekleştirilemedi."
                );


                return View(model);
            }


            var result =
                await _userManager
                    .ResetPasswordAsync(
                        user,
                        model.Token,
                        model.NewPassword
                    );


            if (!result.Succeeded)
            {
                foreach (var error
                         in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description
                    );
                }


                return View(model);
            }


            // =====================================================
            // DAVET AKIŞI
            // =====================================================
            // Firma daveti üzerinden geldiyse
            // e-posta doğrulanmış kabul edilir.

            if (model.IsInvitation)
            {
                user.EmailConfirmed =
                    true;


                var updateResult =
                    await _userManager
                        .UpdateAsync(user);


                if (!updateResult.Succeeded)
                {
                    foreach (var error
                             in updateResult.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty,
                            error.Description
                        );
                    }


                    return View(model);
                }


                return Content(
                    "Davetiniz tamamlandı. Şifreniz oluşturuldu ve hesabınız aktif edildi."
                );
            }


            return Content(
                "Şifreniz başarıyla güncellendi."
            );
        }


        // =========================================================
        // ACCESS DENIED
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> AccessDenied(
            string? returnUrl)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser != null)
            {
                var securityEvent =
                    new SecurityEvent
                    {
                        UserId =
                            currentUser.Id,

                        UserName =
                            currentUser.UserName
                            ?? string.Empty,

                        EventType =
                            "UnauthorizedAccess",

                        Severity =
                            "High",

                        IpAddress =
                            HttpContext.Connection
                                .RemoteIpAddress?
                                .ToString()
                            ?? "Unknown",

                        RequestPath =
                            returnUrl,

                        Description =
                            $"Kullanıcı yetkisi olmayan bir alana erişmeye çalıştı. " +
                            $"Hedef: {returnUrl}",

                        CreatedDate =
                            DateTime.Now,

                        IsResolved =
                            false,

                        ResolvedDate =
                            null
                    };


                _context.SecurityEvents.Add(
                    securityEvent
                );

                await _context.SaveChangesAsync();


                var adminUsers =
                    await _userManager
                        .GetUsersInRoleAsync(
                            "Admin"
                        );


                foreach (var admin
                         in adminUsers)
                {
                    if (string.IsNullOrWhiteSpace(
                        admin.Email))
                    {
                        continue;
                    }


                    await _emailService.SendEmailAsync(
                        admin.Email,
                        "⚠ Security Alert - Yetkisiz Erişim",
                        $@"
                        <h2>⚠ Güvenlik Uyarısı</h2>

                        <p>
                            <strong>Kullanıcı:</strong>
                            {currentUser.UserName}
                        </p>

                        <p>
                            <strong>Olay:</strong>
                            Yetkisiz erişim denemesi
                        </p>

                        <p>
                            <strong>IP:</strong>
                            {securityEvent.IpAddress}
                        </p>

                        <p>
                            <strong>Hedef:</strong>
                            {returnUrl}
                        </p>

                        <p>
                            <strong>Seviye:</strong>
                            High
                        </p>

                        <p>
                            <strong>Tarih:</strong>
                            {securityEvent.CreatedDate}
                        </p>"
                    );
                }
            }


            return View();
        }
    }
}