using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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

        public LoginController(
            SignInManager<AppUser> signInManager,
            UserManager<AppUser> userManager,
            IEmailService emailService,
            Context context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _emailService = emailService;
            _context = context;
        }

        // =========================
        // LOGIN - GET
        // =========================

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // =========================
        // LOGIN - POST
        // =========================

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UserName) ||
                string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(
                    "",
                    "Kullanıcı adı ve şifre boş bırakılamaz."
                );

                return View(model);
            }

            // =========================
            // KULLANICI AKTİF Mİ?
            // =========================

            var loginUser =
                await _userManager.FindByNameAsync(model.UserName);

            if (loginUser != null && !loginUser.IsActive)
            {
                var inactiveAuditLog = new AuditLog
                {
                    UserId = loginUser.Id,

                    UserName =
                        loginUser.UserName ?? string.Empty,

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

                _context.AuditLogs.Add(inactiveAuditLog);

                await _context.SaveChangesAsync();

                ModelState.AddModelError(
                    "",
                    "Bu kullanıcı hesabı pasif durumdadır. Sistem yöneticinizle iletişime geçin."
                );

                return View(model);
            }


            var result = await _signInManager.PasswordSignInAsync(
                model.UserName,
                model.Password,
                false,
                true
            );

            // =========================
            // BAŞARILI GİRİŞ
            // =========================

            if (result.Succeeded)
            {
                var user =
                    loginUser ??
                    await _userManager.FindByNameAsync(model.UserName);

                if (user != null)
                {
                    var auditLog = new AuditLog
                    {
                        UserId = user.Id,
                        UserName = user.UserName!,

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

                    _context.AuditLogs.Add(auditLog);

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }


            // =========================
            // EMAIL DOĞRULANMAMIŞ
            // =========================

            if (result.IsNotAllowed)
            {
                ModelState.AddModelError(
                    "",
                    "Giriş yapabilmek için email adresinizi doğrulamanız gerekiyor."
                );

                return View(model);
            }


            // =========================
            // BAŞARISIZ GİRİŞ
            // =========================

            var failedUser =
                loginUser ??
                await _userManager.FindByNameAsync(model.UserName);

            var ipAddress =
                HttpContext.Connection
                    .RemoteIpAddress?
                    .ToString()
                ?? "Unknown";


            var failedAuditLog = new AuditLog
            {
                UserId =
                    failedUser?.Id ?? string.Empty,

                UserName =
                    model.UserName,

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

            _context.AuditLogs.Add(failedAuditLog);

            await _context.SaveChangesAsync();


            // =========================
            // SON 10 DAKİKADAKİ
            // BAŞARISIZ GİRİŞLER
            // =========================

            var tenMinutesAgo =
                DateTime.Now.AddMinutes(-10);

            var failedAttemptCount =
                await _context.AuditLogs.CountAsync(x =>
                    x.Action == "LoginFailed" &&
                    x.UserName == model.UserName &&
                    x.IpAddress == ipAddress &&
                    x.CreatedDate >= tenMinutesAgo);


            // =========================
            // 5+ BAŞARISIZ GİRİŞ
            // SECURITY EVENT
            // =========================

            if (failedAttemptCount >= 5)
            {
                var recentSecurityEventExists =
                    await _context.SecurityEvents.AnyAsync(x =>
                        x.EventType == "RepeatedFailedLogin" &&
                        x.UserName == model.UserName &&
                        x.IpAddress == ipAddress &&
                        x.CreatedDate >= tenMinutesAgo &&
                        !x.IsResolved);

                if (!recentSecurityEventExists)
                {
                    var securityEvent = new SecurityEvent
                    {
                        UserId =
                            failedUser?.Id,

                        UserName =
                            model.UserName,

                        EventType =
                            "RepeatedFailedLogin",

                        Severity =
                            "High",

                        IpAddress =
                            ipAddress,

                        RequestPath =
                            "/Login/Index",

                        Description =
                            $"Son 10 dakika içerisinde {failedAttemptCount} başarısız giriş denemesi tespit edildi.",

                        CreatedDate =
                            DateTime.Now,

                        IsResolved =
                            false,

                        ResolvedDate =
                            null
                    };

                    _context.SecurityEvents.Add(securityEvent);

                    await _context.SaveChangesAsync();


                    // =========================
                    // ADMINLERE EMAIL
                    // =========================

                    var adminUsers =
                        await _userManager
                            .GetUsersInRoleAsync("Admin");

                    foreach (var admin in adminUsers)
                    {
                        if (string.IsNullOrWhiteSpace(admin.Email))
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
                            {model.UserName}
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


            // =========================
            // HESAP KİLİTLENDİ
            // =========================

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    "",
                    "Çok fazla başarısız giriş denemesi yapıldı. Hesabınız 15 dakika boyunca kilitlendi."
                );

                return View(model);
            }


            ModelState.AddModelError(
                "",
                "Kullanıcı adı veya şifre hatalı."
            );

            return View(model);
        }
        // =========================
        // LOGOUT
        // =========================

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Login");
        }

        // =========================
        // ŞİFREMİ UNUTTUM - GET
        // =========================

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // =========================
        // ŞİFREMİ UNUTTUM - POST
        // =========================

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordViewModel model)
        {
            var user =
                await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                return Content(
                    "Eğer bu email adresi sistemde kayıtlıysa, şifre sıfırlama bağlantısı gönderildi."
                );
            }

            var token =
                await _userManager.GeneratePasswordResetTokenAsync(user);

            var resetLink = Url.Action(
                "ResetPassword",
                "Login",
                new
                {
                    email = model.Email,
                    token = token
                },
                Request.Scheme
            );

            await _emailService.SendEmailAsync(
                model.Email,
                "Şifre Sıfırlama",
                $"<h3>Şifre Sıfırlama</h3>" +
                $"<p>Şifrenizi sıfırlamak için aşağıdaki bağlantıya tıklayın:</p>" +
                $"<a href='{resetLink}'>Şifremi Sıfırla</a>"
            );

            return Content(
                "Eğer bu email adresi sistemde kayıtlıysa, şifre sıfırlama bağlantısı gönderildi."
            );
        }

        // =========================
        // ŞİFRE SIFIRLAMA - GET
        // =========================

        [HttpGet]
        public IActionResult ResetPassword(
    string email,
    string token,
    bool isInvitation = false)
        {
            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token,
                IsInvitation = isInvitation
            };

            return View(model);
        }

        // =========================
        // ŞİFRE SIFIRLAMA - POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
     ResetPasswordViewModel model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError(
                    "",
                    "Şifreler eşleşmiyor."
                );

                return View(model);
            }

            var user =
                await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                return Content(
                    "Kullanıcı bulunamadı."
                );
            }

            var result =
                await _userManager.ResetPasswordAsync(
                    user,
                    model.Token,
                    model.NewPassword
                );

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        "",
                        error.Description
                    );
                }

                return View(model);
            }


            // Firma daveti üzerinden geldiyse
            // e-posta adresini doğrulanmış kabul ediyoruz.
            if (model.IsInvitation)
            {
                user.EmailConfirmed = true;

                var updateResult =
                    await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    foreach (var error in updateResult.Errors)
                    {
                        ModelState.AddModelError(
                            "",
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
        // =========================
        // ACCESS DENIED
        // =========================

        [HttpGet]
        public async Task<IActionResult> AccessDenied(
            string? returnUrl)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser != null)
            {
                var securityEvent = new SecurityEvent
                {
                    UserId = currentUser.Id,
                    UserName = currentUser.UserName!,

                    EventType =
                        "UnauthorizedAccess",

                    Severity = "High",

                    IpAddress =
                        HttpContext.Connection
                            .RemoteIpAddress?
                            .ToString()
                        ?? "Unknown",

                    RequestPath = returnUrl,

                    Description =
                        $"Kullanıcı yetkisi olmayan bir alana erişmeye çalıştı. Hedef: {returnUrl}",

                    CreatedDate = DateTime.Now,

                    IsResolved = false,
                    ResolvedDate = null
                };

                _context.SecurityEvents.Add(securityEvent);
                await _context.SaveChangesAsync();

                var adminUsers =
                    await _userManager
                        .GetUsersInRoleAsync("Admin");

                foreach (var admin in adminUsers)
                {
                    if (string.IsNullOrWhiteSpace(admin.Email))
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