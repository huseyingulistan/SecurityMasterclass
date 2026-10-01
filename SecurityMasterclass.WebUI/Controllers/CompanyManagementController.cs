using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Models;
using SecurityMasterclass.WebUI.Services;

namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize(Policy = "CompanyManager")]
    public class CompanyManagementController : Controller
    {
        private readonly Context _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly ISecuritySettingsService _securitySettingsService;

        public CompanyManagementController(
     Context context,
     UserManager<AppUser> userManager,
     IEmailService emailService,
     ISecuritySettingsService securitySettingsService)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
            _securitySettingsService = securitySettingsService;
        }


        // =========================================================
        // SON AKTİF COMPANY MANAGER KONTROLÜ
        // =========================================================

        private async Task<bool> IsLastActiveCompanyManagerAsync(
            AppUser targetUser)
        {
            if (string.IsNullOrWhiteSpace(targetUser.CompanyId))
            {
                return false;
            }

            if (!targetUser.IsActive)
            {
                return false;
            }

            if (!targetUser.CompanyRoleId.HasValue)
            {
                return false;
            }


            var currentRole =
                await _context.CompanyRoles
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.CompanyRoleId ==
                        targetUser.CompanyRoleId.Value

                        && x.CompanyId ==
                        targetUser.CompanyId
                    );


            if (currentRole == null ||
                !currentRole.IsActive ||
                !currentRole.CanManageCompany)
            {
                return false;
            }


            var anotherManagerExists =
                await _context.Users
                    .AnyAsync(x =>

                        x.CompanyId ==
                        targetUser.CompanyId

                        && x.Id !=
                           targetUser.Id

                        && x.IsActive

                        && x.CompanyRole != null

                        && x.CompanyRole.IsActive

                        && x.CompanyRole.CanManageCompany
                    );


            return !anotherManagerExists;
        }


        // =========================================================
        // FİRMAM
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> MyCompany()
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser == null)
            {
                return Unauthorized();
            }


            if (string.IsNullOrWhiteSpace(
                currentUser.CompanyId))
            {
                return Forbid();
            }


            var company =
                await _context.Companies
                    .FirstOrDefaultAsync(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.IsActive
                    );


            if (company == null)
            {
                return NotFound();
            }


            var users =
                await _context.Users
                    .Where(x =>
                        x.CompanyId ==
                        currentUser.CompanyId)
                    .OrderBy(x =>
                        x.UserName)
                    .ToListAsync();


            var roles =
                await _context.CompanyRoles
                    .Where(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.IsActive
                    )
                    .OrderBy(x =>
                        x.Name)
                    .ToListAsync();


            var model =
                new CompanyManagementViewModel
                {
                    CompanyId =
                        company.CompanyId,

                    CompanyName =
                        company.Name,

                    IsActive =
                        company.IsActive,

                    CreatedDate =
                        company.CreatedDate,

                    Users =
                        users,

                    Roles =
                        roles
                };


            return View(model);
        }


        // =========================================================
        // FİRMA ROLÜ OLUŞTUR - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> CreateRole()
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser == null)
            {
                return Unauthorized();
            }


            if (string.IsNullOrWhiteSpace(
                currentUser.CompanyId))
            {
                return Forbid();
            }


            var companyExists =
                await _context.Companies
                    .AnyAsync(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.IsActive
                    );


            if (!companyExists)
            {
                return NotFound();
            }


            var model =
                new CreateCompanyRoleViewModel
                {
                    CompanyId =
                        currentUser.CompanyId
                };


            return View(model);
        }


        // =========================================================
        // FİRMA ROLÜ OLUŞTUR - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(
            CreateCompanyRoleViewModel model)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser == null)
            {
                return Unauthorized();
            }


            if (string.IsNullOrWhiteSpace(
                currentUser.CompanyId))
            {
                return Forbid();
            }


            // Formdan gelen CompanyId'ye güvenmiyoruz.
            ModelState.Remove(
                nameof(model.CompanyId)
            );


            // Tenant bilgisi oturum açmış
            // kullanıcıdan alınır.
            model.CompanyId =
                currentUser.CompanyId;


            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var company =
                await _context.Companies
                    .FirstOrDefaultAsync(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.IsActive
                    );


            if (company == null)
            {
                return NotFound();
            }


            var roleName =
                model.Name.Trim();


            var roleExists =
                await _context.CompanyRoles
                    .AnyAsync(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.Name ==
                           roleName
                    );


            if (roleExists)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Firmanızda aynı isimde bir rol zaten mevcut."
                );


                return View(model);
            }


            var companyRole =
                new CompanyRole
                {
                    CompanyId =
                        currentUser.CompanyId,

                    Name =
                        roleName,

                    Description =
                        model.Description?
                            .Trim(),

                    CanManageCompany =
                        model.CanManageCompany,

                    IsActive =
                        true,

                    CreatedDate =
                        DateTime.UtcNow
                };


            _context.CompanyRoles.Add(
                companyRole
            );


            // =====================================================
            // AUDIT LOG
            // =====================================================

            var auditLog =
                new AuditLog
                {
                    UserId =
                        currentUser.Id,

                    UserName =
                        currentUser.UserName
                        ?? string.Empty,

                    Action =
                        "CompanyRoleCreated",

                    ControllerName =
                        "CompanyManagement",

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
                        $"{roleName} rolü " +
                        $"{company.Name} firması için oluşturuldu."
                };


            _context.AuditLogs.Add(
                auditLog
            );


            await _context.SaveChangesAsync();


            TempData["CompanyRoleSuccess"] =
                $"{roleName} rolü başarıyla oluşturuldu.";


            return RedirectToAction(
                nameof(MyCompany)
            );
        }


        // =========================================================
        // FİRMA KULLANICISI OLUŞTUR - GET
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> CreateUser()
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser == null)
            {
                return Unauthorized();
            }


            if (string.IsNullOrWhiteSpace(
                currentUser.CompanyId))
            {
                return Forbid();
            }


            var companyExists =
                await _context.Companies
                    .AnyAsync(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.IsActive
                    );


            if (!companyExists)
            {
                return NotFound();
            }


            var model =
                new CreateCompanyUserViewModel
                {
                    CompanyId =
                        currentUser.CompanyId
                };


            ViewBag.CompanyRoles =
                await _context.CompanyRoles
                    .Where(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.IsActive
                    )
                    .OrderBy(x =>
                        x.Name)
                    .ToListAsync();


            return View(model);
        }


        // =========================================================
        // FİRMA KULLANICISI OLUŞTUR - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(
            CreateCompanyUserViewModel model)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser == null)
            {
                return Unauthorized();
            }


            if (string.IsNullOrWhiteSpace(
                currentUser.CompanyId))
            {
                return Forbid();
            }


            async Task LoadCompanyRoles()
            {
                ViewBag.CompanyRoles =
                    await _context.CompanyRoles
                        .Where(x =>

                            x.CompanyId ==
                            currentUser.CompanyId

                            && x.IsActive
                        )
                        .OrderBy(x =>
                            x.Name)
                        .ToListAsync();
            }


            // Formdan gelen CompanyId'ye güvenmiyoruz.
            ModelState.Remove(
                nameof(model.CompanyId)
            );


            model.CompanyId =
                currentUser.CompanyId;


            if (!ModelState.IsValid)
            {
                await LoadCompanyRoles();

                return View(model);
            }


            var company =
                await _context.Companies
                    .FirstOrDefaultAsync(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.IsActive
                    );


            if (company == null)
            {
                return NotFound();
            }


            CompanyRole? companyRole =
                null;


            // Seçilen firma rolü gerçekten
            // aynı tenant'a ait mi?
            if (model.CompanyRoleId.HasValue)
            {
                companyRole =
                    await _context.CompanyRoles
                        .FirstOrDefaultAsync(x =>

                            x.CompanyRoleId ==
                            model.CompanyRoleId.Value

                            && x.CompanyId ==
                            currentUser.CompanyId

                            && x.IsActive
                        );


                if (companyRole == null)
                {
                    ModelState.AddModelError(
                        nameof(model.CompanyRoleId),
                        "Seçilen rol firmanıza ait değil."
                    );


                    await LoadCompanyRoles();


                    return View(model);
                }
            }


            // =====================================================
            // USERNAME KONTROLÜ
            // =====================================================

            var existingUserName =
                await _userManager
                    .FindByNameAsync(
                        model.UserName.Trim()
                    );


            if (existingUserName != null)
            {
                ModelState.AddModelError(
                    nameof(model.UserName),
                    "Bu kullanıcı adı zaten kullanılıyor."
                );


                await LoadCompanyRoles();


                return View(model);
            }


            // =====================================================
            // EMAIL KONTROLÜ
            // =====================================================

            var securitySettings =
       await _securitySettingsService.GetAsync();


            // =====================================================
            // BENZERSİZ E-POSTA KONTROLÜ
            // =====================================================

            if (securitySettings.RequireUniqueEmail)
            {
                var existingEmail =
                    await _userManager.FindByEmailAsync(
                        model.Email.Trim()
                    );

                if (existingEmail != null)
                {
                    ModelState.AddModelError(
                        nameof(model.Email),
                        "Bu e-posta adresi zaten kullanılıyor."
                    );

                    await LoadCompanyRoles();

                    return View(model);
                }
            }


            // =====================================================
            // KULLANICI OLUŞTUR
            // =====================================================



            var user = new AppUser
            {
                Name = model.Name.Trim(),
                Surname = model.Surname.Trim(),

                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),

                EmailConfirmed = false,

                LockoutEnabled =
                    securitySettings.LockoutAllowedForNewUsers,

                CompanyId =
                    currentUser.CompanyId,

                CompanyRoleId =
                    model.CompanyRoleId
            };

            var createResult =
                await _userManager
                    .CreateAsync(user);


            if (!createResult.Succeeded)
            {
                foreach (var error
                         in createResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description
                    );
                }


                await LoadCompanyRoles();


                return View(model);
            }


            // =====================================================
            // GLOBAL IDENTITY ROLE
            // =====================================================

            var roleResult =
                await _userManager
                    .AddToRoleAsync(
                        user,
                        "User"
                    );


            if (!roleResult.Succeeded)
            {
                await _userManager
                    .DeleteAsync(user);


                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcının sistem rolü atanamadı."
                );


                await LoadCompanyRoles();


                return View(model);
            }


            // =====================================================
            // DAVET TOKEN
            // =====================================================

            var invitationToken =
                await _userManager
                    .GeneratePasswordResetTokenAsync(
                        user
                    );


            var invitationLink = Url.Action(
    "ResetPassword",
    "Login",
    new
    {
        userId = user.Id,
        email = user.Email,
        token = invitationToken,
        isInvitation = true
    },
    Request.Scheme
);


            if (string.IsNullOrWhiteSpace(
                invitationLink))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Davet bağlantısı oluşturulamadı."
                );


                await LoadCompanyRoles();


                return View(model);
            }


            // =====================================================
            // DAVET EMAIL
            // =====================================================

            await _emailService.SendEmailAsync(
                user.Email!,
                $"{company.Name} - Hesap Daveti",
                $@"
                    <h2>Hesabınız Oluşturuldu</h2>

                    <p>
                        Merhaba {user.Name} {user.Surname},
                    </p>

                    <p>
                        <strong>{company.Name}</strong>
                        için kullanıcı hesabınız oluşturuldu.
                    </p>

                    <p>
                        Kullanıcı adınız:
                        <strong>{user.UserName}</strong>
                    </p>

                    <p>
                        Hesabınızı aktif etmek ve şifrenizi belirlemek için
                        aşağıdaki bağlantıya tıklayın:
                    </p>

                    <p>
                        <a href='{invitationLink}'>
                            Hesabımı Aktif Et ve Şifremi Oluştur
                        </a>
                    </p>

                    <p>
                        Bu bağlantıyı yalnızca siz kullanmalısınız.
                    </p>"
            );


            // =====================================================
            // AUDIT LOG
            // =====================================================

            var auditLog =
                new AuditLog
                {
                    UserId =
                        currentUser.Id,

                    UserName =
                        currentUser.UserName
                        ?? string.Empty,

                    Action =
                        "CompanyUserCreated",

                    ControllerName =
                        "CompanyManagement",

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
                        $"{user.UserName} kullanıcısı " +
                        $"{company.Name} firması için " +
                        $"{companyRole?.Name ?? "rolsüz"} " +
                        $"rolü ile oluşturuldu."
                };


            _context.AuditLogs.Add(
                auditLog
            );


            await _context.SaveChangesAsync();


            TempData["CompanyUserSuccess"] =
                $"{user.UserName} kullanıcısı başarıyla oluşturuldu.";


            return RedirectToAction(
                nameof(MyCompany)
            );
        }


        // =========================================================
        // KULLANICI DETAYI
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> UserDetail(
            string id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser == null)
            {
                return Unauthorized();
            }


            if (string.IsNullOrWhiteSpace(
                currentUser.CompanyId))
            {
                return Forbid();
            }


            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }


            // IDOR / TENANT KONTROLÜ
            var targetUser =
                await _context.Users
                    .FirstOrDefaultAsync(x =>

                        x.Id == id

                        && x.CompanyId ==
                           currentUser.CompanyId
                    );


            if (targetUser == null)
            {
                return NotFound();
            }


            var availableRoles =
                await _context.CompanyRoles
                    .Where(x =>

                        x.CompanyId ==
                        currentUser.CompanyId

                        && x.IsActive
                    )
                    .OrderBy(x =>
                        x.Name)
                    .ToListAsync();


            var model =
                new CompanyUserDetailViewModel
                {
                    UserId =
                        targetUser.Id,

                    UserName =
                        targetUser.UserName
                        ?? string.Empty,

                    Email =
                        targetUser.Email
                        ?? string.Empty,

                    Name =
                        targetUser.Name,

                    Surname =
                        targetUser.Surname,

                    CompanyRoleId =
                        targetUser.CompanyRoleId,

                    IsActive =
                        targetUser.IsActive,

                    AvailableRoles =
                        availableRoles
                };


            return View(model);
        }


        // =========================================================
        // KULLANICI FİRMA ROLÜNÜ GÜNCELLE
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(
            string userId,
            int? companyRoleId)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser == null)
            {
                return Unauthorized();
            }


            if (string.IsNullOrWhiteSpace(
                currentUser.CompanyId))
            {
                return Forbid();
            }


            if (string.IsNullOrWhiteSpace(
                userId))
            {
                return BadRequest();
            }


            // =====================================================
            // TENANT KONTROLÜ
            // =====================================================

            var targetUser =
                await _context.Users
                    .FirstOrDefaultAsync(x =>

                        x.Id ==
                        userId

                        && x.CompanyId ==
                           currentUser.CompanyId
                    );


            if (targetUser == null)
            {
                return NotFound();
            }


            CompanyRole? companyRole =
                null;


            // =====================================================
            // YENİ ROL KONTROLÜ
            // =====================================================

            if (companyRoleId.HasValue)
            {
                companyRole =
                    await _context.CompanyRoles
                        .FirstOrDefaultAsync(x =>

                            x.CompanyRoleId ==
                            companyRoleId.Value

                            && x.CompanyId ==
                            currentUser.CompanyId

                            && x.IsActive
                        );


                if (companyRole == null)
                {
                    return BadRequest();
                }
            }


            // =====================================================
            // SON AKTİF COMPANY MANAGER KORUMASI
            // =====================================================

            var newRoleCanManageCompany =
                companyRole?
                    .CanManageCompany
                == true;


            // Yeni rol yönetici değilse,
            // hedef kullanıcı son yöneticiyse işlem engellenir.
            if (!newRoleCanManageCompany)
            {
                var isLastManager =
                    await IsLastActiveCompanyManagerAsync(
                        targetUser
                    );


                if (isLastManager)
                {
                    TempData["CompanyUserError"] =
                        "Firmanın son aktif yöneticisinin " +
                        "yönetim yetkisi kaldırılamaz.";


                    return RedirectToAction(
                        nameof(UserDetail),
                        new
                        {
                            id = userId
                        }
                    );
                }
            }


            targetUser.CompanyRoleId =
                companyRoleId;


            var result =
                await _userManager.UpdateAsync(
                    targetUser
                );


            if (!result.Succeeded)
            {
                TempData["CompanyUserError"] =
                    "Kullanıcının firma rolü güncellenemedi.";


                return RedirectToAction(
                    nameof(UserDetail),
                    new
                    {
                        id = userId
                    }
                );
            }


            // =====================================================
            // AUDIT LOG
            // =====================================================

            var auditLog =
                new AuditLog
                {
                    UserId =
                        currentUser.Id,

                    UserName =
                        currentUser.UserName
                        ?? string.Empty,

                    Action =
                        "CompanyUserRoleChanged",

                    ControllerName =
                        "CompanyManagement",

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
                        $"{targetUser.UserName} kullanıcısının " +
                        $"firma rolü " +
                        $"{companyRole?.Name ?? "Rolsüz"} " +
                        $"olarak değiştirildi."
                };


            _context.AuditLogs.Add(
                auditLog
            );


            await _context.SaveChangesAsync();


            TempData["CompanyUserSuccess"] =
                $"{targetUser.UserName} kullanıcısının " +
                $"firma rolü güncellendi.";


            return RedirectToAction(
                nameof(MyCompany)
            );
        }


        // =========================================================
        // KULLANICI AKTİF / PASİF
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserActive(
            string userId)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);


            if (currentUser == null)
            {
                return Unauthorized();
            }


            if (string.IsNullOrWhiteSpace(
                currentUser.CompanyId))
            {
                return Forbid();
            }


            if (string.IsNullOrWhiteSpace(
                userId))
            {
                return BadRequest();
            }


            // =====================================================
            // KENDİNİ PASİF YAPMA KORUMASI
            // =====================================================

            if (currentUser.Id == userId)
            {
                TempData["CompanyUserError"] =
                    "Kendi hesabınızı pasif duruma getiremezsiniz.";


                return RedirectToAction(
                    nameof(UserDetail),
                    new
                    {
                        id = userId
                    }
                );
            }


            // =====================================================
            // TENANT KONTROLÜ
            // =====================================================

            var targetUser =
                await _context.Users
                    .FirstOrDefaultAsync(x =>

                        x.Id ==
                        userId

                        && x.CompanyId ==
                           currentUser.CompanyId
                    );


            if (targetUser == null)
            {
                return NotFound();
            }


            // =====================================================
            // SON AKTİF COMPANY MANAGER KORUMASI
            // =====================================================

            // Kullanıcı şu anda aktifse,
            // yapılacak işlem onu pasif hale getirecek.
            if (targetUser.IsActive)
            {
                var isLastManager =
                    await IsLastActiveCompanyManagerAsync(
                        targetUser
                    );


                if (isLastManager)
                {
                    TempData["CompanyUserError"] =
                        "Firmanın son aktif yöneticisi " +
                        "pasif duruma getirilemez.";


                    return RedirectToAction(
                        nameof(UserDetail),
                        new
                        {
                            id = userId
                        }
                    );
                }
            }


            // =====================================================
            // AKTİF / PASİF DURUMUNU DEĞİŞTİR
            // =====================================================

            targetUser.IsActive =
                !targetUser.IsActive;


            var updateResult =
                await _userManager.UpdateAsync(
                    targetUser
                );


            if (!updateResult.Succeeded)
            {
                TempData["CompanyUserError"] =
                    "Kullanıcının hesap durumu güncellenemedi.";


                return RedirectToAction(
                    nameof(UserDetail),
                    new
                    {
                        id = userId
                    }
                );
            }


            // =====================================================
            // SECURITY STAMP
            // Mevcut oturumları geçersiz hale getir.
            // =====================================================

            var securityStampResult =
                await _userManager
                    .UpdateSecurityStampAsync(
                        targetUser
                    );


            if (!securityStampResult.Succeeded)
            {
                TempData["CompanyUserError"] =
                    "Kullanıcının oturum bilgileri güncellenemedi.";


                return RedirectToAction(
                    nameof(UserDetail),
                    new
                    {
                        id = userId
                    }
                );
            }


            // =====================================================
            // AUDIT LOG
            // =====================================================

            var auditLog =
                new AuditLog
                {
                    UserId =
                        currentUser.Id,

                    UserName =
                        currentUser.UserName
                        ?? string.Empty,

                    Action =
                        targetUser.IsActive
                            ? "CompanyUserActivated"
                            : "CompanyUserDeactivated",

                    ControllerName =
                        "CompanyManagement",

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
                        targetUser.IsActive

                            ? $"{targetUser.UserName} kullanıcısı " +
                              $"aktif hale getirildi."

                            : $"{targetUser.UserName} kullanıcısı " +
                              $"pasif hale getirildi."
                };


            _context.AuditLogs.Add(
                auditLog
            );


            await _context.SaveChangesAsync();


            TempData["CompanyUserSuccess"] =
                targetUser.IsActive

                    ? $"{targetUser.UserName} kullanıcısı " +
                      $"aktif hale getirildi."

                    : $"{targetUser.UserName} kullanıcısı " +
                      $"pasif hale getirildi.";


            return RedirectToAction(
                nameof(UserDetail),
                new
                {
                    id = userId
                }
            );
        }
    }
}