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
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly Context _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;


        public AdminController(
     Context context,
     UserManager<AppUser> userManager,
     IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
        }

        // =========================================
        // ADMIN DASHBOARD
        // =========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var last24Hours =
                DateTime.Now.AddHours(-24);

            var chartStartDate =
                DateTime.Today.AddDays(-6);


            var loginLogsLast7Days =
                await _context.AuditLogs
                    .Where(x =>
                        x.CreatedDate >= chartStartDate &&
                        (
                            x.Action == "LoginSuccess" ||
                            x.Action == "LoginFailed"
                        ))
                    .ToListAsync();


            var model =
                new AdminDashboardViewModel
                {
                    TotalUsers =
                        await _context.Users
                            .CountAsync(),

                    TotalMessages =
                        await _context.Messages
                            .CountAsync(),

                    TotalAuditLogs =
                        await _context.AuditLogs
                            .CountAsync(),

                    TotalSecurityEvents =
                        await _context.SecurityEvents
                            .CountAsync(),


                    // =================================
                    // SECURITY EVENT COUNTS
                    // =================================

                    UnresolvedSecurityEvents =
                        await _context.SecurityEvents
                            .CountAsync(x =>
                                !x.IsResolved),


                    HighOrCriticalEvents =
                        await _context.SecurityEvents
                            .CountAsync(x =>
                                !x.IsResolved &&
                                (
                                    x.Severity == "High" ||
                                    x.Severity == "Critical"
                                )),


                    CriticalSecurityEventCount =
                        await _context.SecurityEvents
                            .CountAsync(x =>
                                x.Severity == "Critical"),


                    HighSecurityEventCount =
                        await _context.SecurityEvents
                            .CountAsync(x =>
                                x.Severity == "High"),


                    MediumSecurityEventCount =
                        await _context.SecurityEvents
                            .CountAsync(x =>
                                x.Severity == "Medium"),


                    LowSecurityEventCount =
                        await _context.SecurityEvents
                            .CountAsync(x =>
                                x.Severity == "Low"),


                    // =================================
                    // LOGIN STATISTICS
                    // =================================

                    SuccessfulLoginsLast24Hours =
                        await _context.AuditLogs
                            .CountAsync(x =>
                                x.Action == "LoginSuccess" &&
                                x.CreatedDate >= last24Hours),


                    FailedLoginsLast24Hours =
                        await _context.AuditLogs
                            .CountAsync(x =>
                                x.Action == "LoginFailed" &&
                                x.CreatedDate >= last24Hours),


                    LockedUsers =
                        await _context.Users
                            .CountAsync(x =>
                                x.LockoutEnd != null &&
                                x.LockoutEnd >
                                DateTimeOffset.UtcNow),


                    // =================================
                    // RECENT SECURITY EVENTS
                    // =================================

                    RecentSecurityEvents =
                        await _context.SecurityEvents
                            .OrderByDescending(
                                x => x.CreatedDate)
                            .Take(5)
                            .ToListAsync(),


                    // =================================
                    // RECENT AUDIT LOGS
                    // =================================

                    RecentAuditLogs =
                        await _context.AuditLogs
                            .OrderByDescending(
                                x => x.CreatedDate)
                            .Take(8)
                            .ToListAsync()
                };


            // =========================================
            // SECURITY HEALTH SCORE
            // =========================================

            var securityHealthScore = 100;


            securityHealthScore -=
                model.HighOrCriticalEvents * 10;


            securityHealthScore -=
                model.LockedUsers * 5;


            securityHealthScore -=
                model.FailedLoginsLast24Hours * 2;


            if (securityHealthScore < 0)
            {
                securityHealthScore = 0;
            }


            model.SecurityHealthScore =
                securityHealthScore;


            // =========================================
            // SON 7 GÜNLÜK LOGIN GRAFİĞİ
            // =========================================

            for (int i = 0; i < 7; i++)
            {
                var date =
                    chartStartDate.AddDays(i);


                model.LoginChartLabels.Add(
                    date.ToString("dd MMM")
                );


                model.SuccessfulLoginChartData.Add(
                    loginLogsLast7Days.Count(x =>
                        x.Action == "LoginSuccess" &&
                        x.CreatedDate.Date == date.Date)
                );


                model.FailedLoginChartData.Add(
                    loginLogsLast7Days.Count(x =>
                        x.Action == "LoginFailed" &&
                        x.CreatedDate.Date == date.Date)
                );
            }


            return View(model);
        }


        // =========================================
        // USER MANAGEMENT
        // =========================================

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users =
                await _userManager.Users
                    .OrderBy(x => x.UserName)
                    .ToListAsync();


            var model =
                new List<AdminUserViewModel>();


            foreach (var user in users)
            {
                var roles =
                    await _userManager
                        .GetRolesAsync(user);


                var role =
                    roles.FirstOrDefault()
                    ?? "Role Yok";


                var isLocked =
                    user.LockoutEnd != null &&
                    user.LockoutEnd >
                    DateTimeOffset.UtcNow;


                model.Add(
                    new AdminUserViewModel
                    {
                        Id =
                            user.Id,

                        UserName =
                            user.UserName
                            ?? string.Empty,

                        Email =
                            user.Email
                            ?? string.Empty,

                        Name =
                            user.Name
                            ?? string.Empty,

                        Surname =
                            user.Surname
                            ?? string.Empty,

                        Role =
                            role,

                        EmailConfirmed =
                            user.EmailConfirmed,

                        IsLocked =
                            isLocked,

                        AccessFailedCount =
                            user.AccessFailedCount
                    }
                );
            }


            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> UserDetail(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);

            var availableRoles = await _context.Roles
                .Where(x => x.Name != null)
                .OrderBy(x => x.Name)
                .Select(x => x.Name!)
                .ToListAsync();

            var availableCompanies = await _context.Companies
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            var availableCompanyRoles = await _context.CompanyRoles
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            var companyName = string.Empty;

            if (!string.IsNullOrWhiteSpace(user.CompanyId))
            {
                companyName = await _context.Companies
                    .Where(x => x.CompanyId == user.CompanyId)
                    .Select(x => x.Name)
                    .FirstOrDefaultAsync()
                    ?? string.Empty;
            }

            var companyRoleName = string.Empty;

            if (user.CompanyRoleId.HasValue)
            {
                companyRoleName = await _context.CompanyRoles
                    .Where(x => x.CompanyRoleId == user.CompanyRoleId.Value)
                    .Select(x => x.Name)
                    .FirstOrDefaultAsync()
                    ?? string.Empty;
            }

            var isLocked =
                user.LockoutEnd != null &&
                user.LockoutEnd > DateTimeOffset.UtcNow;

            var model = new AdminUserDetailViewModel
            {
                Id = user.Id,

                UserName =
                    user.UserName ?? string.Empty,

                Email =
                    user.Email ?? string.Empty,

                Name =
                    user.Name ?? string.Empty,

                Surname =
                    user.Surname ?? string.Empty,

                Role =
                    roles.FirstOrDefault() ?? "Role Yok",

                EmailConfirmed =
                    user.EmailConfirmed,

                IsLocked =
                    isLocked,

                AccessFailedCount =
                    user.AccessFailedCount,

                LockoutEnd =
                    user.LockoutEnd,

                AvailableRoles =
                    availableRoles,

                CompanyId =
                    user.CompanyId,

                CompanyName =
                    companyName,

                CompanyRoleId =
                    user.CompanyRoleId,

                CompanyRoleName =
                    companyRoleName,

                AvailableCompanies =
                    availableCompanies,

                AvailableCompanyRoles =
                    availableCompanyRoles
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeUserRole(
    string userId,
    string roleName)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(roleName))
            {
                return BadRequest();
            }

            var user =
                await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }


            var adminUser =
                await _userManager.GetUserAsync(User);

            if (adminUser == null)
            {
                return Unauthorized();
            }


            // Admin kendi rolünü değiştiremesin.
            if (adminUser.Id == user.Id)
            {
                TempData["RoleError"] =
                    "Kendi admin rolünüzü değiştiremezsiniz.";

                return RedirectToAction(
                    "UserDetail",
                    new { id = userId }
                );
            }


            var roleExists =
                await _context.Roles.AnyAsync(x =>
                    x.Name == roleName);

            if (!roleExists)
            {
                return BadRequest();
            }


            var currentRoles =
                await _userManager.GetRolesAsync(user);


            if (currentRoles.Any())
            {
                var removeResult =
                    await _userManager.RemoveFromRolesAsync(
                        user,
                        currentRoles
                    );

                if (!removeResult.Succeeded)
                {
                    TempData["RoleError"] =
                        "Mevcut rol kaldırılamadı.";

                    return RedirectToAction(
                        "UserDetail",
                        new { id = userId }
                    );
                }
            }


            var addResult =
                await _userManager.AddToRoleAsync(
                    user,
                    roleName
                );


            if (!addResult.Succeeded)
            {
                TempData["RoleError"] =
                    "Yeni rol atanamadı.";

                return RedirectToAction(
                    "UserDetail",
                    new { id = userId }
                );
            }


            var auditLog = new AuditLog
            {
                UserId = adminUser.Id,

                UserName =
                    adminUser.UserName ?? string.Empty,

                Action = "ChangeUserRole",

                ControllerName = "Admin",

                IpAddress =
                    HttpContext.Connection
                        .RemoteIpAddress?
                        .ToString()
                    ?? "Unknown",

                CreatedDate = DateTime.Now,

                IsSuccess = true,

                Description =
                    $"{user.UserName} kullanıcısının rolü {roleName} olarak değiştirildi."
            };


            _context.AuditLogs.Add(auditLog);

            await _context.SaveChangesAsync();


            TempData["RoleSuccess"] =
                $"{user.UserName} kullanıcısının rolü {roleName} olarak değiştirildi.";


            return RedirectToAction(
                "UserDetail",
                new { id = userId }
            );
        }



        // =========================================
        // AUDIT LOGS
        // =========================================

        [HttpGet]
        public async Task<IActionResult> AuditLogs()
        {
            var logs =
                await _context.AuditLogs
                    .OrderByDescending(
                        x => x.CreatedDate)
                    .ToListAsync();


            return View(logs);
        }


        // =========================================
        // SECURITY EVENTS
        // =========================================

        [HttpGet]
        public async Task<IActionResult> SecurityEvents()
        {
            var events =
                await _context.SecurityEvents
                    .OrderByDescending(
                        x => x.CreatedDate)
                    .ToListAsync();


            return View(events);
        }


        // =========================================
        // RESOLVE SECURITY EVENT
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>
            ResolveSecurityEvent(int id)
        {
            var securityEvent =
                await _context.SecurityEvents
                    .FirstOrDefaultAsync(x =>
                        x.SecurityEventId == id);


            if (securityEvent == null)
            {
                return NotFound();
            }


            securityEvent.IsResolved = true;

            securityEvent.ResolvedDate =
                DateTime.Now;


            await _context.SaveChangesAsync();


            return RedirectToAction(
                nameof(SecurityEvents)
            );
        }


        // =========================================
        // UNLOCK USER
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnlockUser(
            string userId,
            int securityEventId)
        {
            var user =
                await _userManager
                    .FindByIdAsync(userId);


            if (user == null)
            {
                return NotFound();
            }


            var adminUser =
                await _userManager
                    .GetUserAsync(User);


            if (adminUser == null)
            {
                return Unauthorized();
            }


            var securityEvent =
                await _context.SecurityEvents
                    .FirstOrDefaultAsync(x =>
                        x.SecurityEventId ==
                            securityEventId &&
                        x.UserId ==
                            userId);


            if (securityEvent == null)
            {
                return NotFound();
            }


            // Hesap kilidini kaldır
            await _userManager
                .SetLockoutEndDateAsync(
                    user,
                    null
                );


            // Başarısız giriş sayacını sıfırla
            await _userManager
                .ResetAccessFailedCountAsync(
                    user
                );


            // İlgili Security Event'i çöz
            securityEvent.IsResolved = true;

            securityEvent.ResolvedDate =
                DateTime.Now;


            // =====================================
            // ADMIN İŞLEMİNİ AUDIT LOG'A KAYDET
            // =====================================

            var auditLog =
                new AuditLog
                {
                    UserId =
                        adminUser.Id,

                    UserName =
                        adminUser.UserName
                        ?? string.Empty,

                    Action =
                        "UnlockUser",

                    ControllerName =
                        "Admin",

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
                        $"{user.UserName} kullanıcısının " +
                        "hesap kilidi admin tarafından " +
                        "kaldırıldı ve ilgili güvenlik " +
                        "olayı çözüldü."
                };


            _context.AuditLogs.Add(
                auditLog
            );


            await _context.SaveChangesAsync();


            return RedirectToAction(
                nameof(SecurityEvents)
            );
        }

        [HttpGet]
        public IActionResult CreateCompany()
        {
            return View(new CreateCompanyViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCompany(CreateCompanyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var companyName = model.Name.Trim();

            var companyExists = await _context.Companies
                .AnyAsync(x => x.Name == companyName);

            if (companyExists)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Bu isimde bir firma zaten mevcut."
                );

                return View(model);
            }

            var company = new Company
            {
                Name = companyName,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.Companies.Add(company);

            await _context.SaveChangesAsync();

            TempData["CompanySuccess"] =
                $"{company.Name} firması başarıyla oluşturuldu.";

            return RedirectToAction("CreateCompany");
        }

        [HttpGet]
        public async Task<IActionResult> CreateCompanyRole(string companyId)
        {
            if (string.IsNullOrWhiteSpace(companyId))
            {
                return NotFound();
            }

            var companyExists = await _context.Companies
                .AnyAsync(x => x.CompanyId == companyId);

            if (!companyExists)
            {
                return NotFound();
            }

            var model = new CreateCompanyRoleViewModel
            {
                CompanyId = companyId
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCompanyRole(
    CreateCompanyRoleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var company = await _context.Companies
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == model.CompanyId);

            if (company == null)
            {
                return NotFound();
            }

            var roleName = model.Name.Trim();

            var roleExists = await _context.CompanyRoles
                .AnyAsync(x =>
                    x.CompanyId == model.CompanyId &&
                    x.Name == roleName);

            if (roleExists)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Bu firmada aynı isimde bir rol zaten mevcut."
                );

                return View(model);
            }

            var companyRole = new CompanyRole
            {
                CompanyId = model.CompanyId,
                Name = roleName,
                Description = model.Description?.Trim(),

                CanManageCompany = model.CanManageCompany,

                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.CompanyRoles.Add(companyRole);

            await _context.SaveChangesAsync();

            TempData["CompanyRoleSuccess"] =
                $"{roleName} rolü başarıyla oluşturuldu.";

            return RedirectToAction(
                "CreateCompanyRole",
                new
                {
                    companyId = model.CompanyId
                }
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserCompany(
    string userId,
    string companyId,
    int? companyRoleId)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(companyId))
            {
                return BadRequest();
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            var company = await _context.Companies
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.IsActive);

            if (company == null)
            {
                return NotFound();
            }

            CompanyRole? companyRole = null;

            if (companyRoleId.HasValue)
            {
                companyRole = await _context.CompanyRoles
                    .FirstOrDefaultAsync(x =>
                        x.CompanyRoleId == companyRoleId.Value &&
                        x.CompanyId == companyId &&
                        x.IsActive);

                if (companyRole == null)
                {
                    TempData["CompanyError"] =
                        "Seçilen rol bu firmaya ait değil.";

                    return RedirectToAction(
                        "UserDetail",
                        new { id = userId }
                    );
                }
            }

            user.CompanyId = companyId;
            user.CompanyRoleId = companyRoleId;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                TempData["CompanyError"] =
                    "Kullanıcı firma bilgileri güncellenemedi.";

                return RedirectToAction(
                    "UserDetail",
                    new { id = userId }
                );
            }

            var adminUser = await _userManager.GetUserAsync(User);

            if (adminUser != null)
            {
                var auditLog = new AuditLog
                {
                    UserId = adminUser.Id,

                    UserName =
                        adminUser.UserName ?? string.Empty,

                    Action = "UpdateUserCompany",

                    ControllerName = "Admin",

                    IpAddress =
                        HttpContext.Connection
                            .RemoteIpAddress?
                            .ToString()
                        ?? "Unknown",

                    CreatedDate = DateTime.Now,

                    IsSuccess = true,

                    Description =
                        $"{user.UserName} kullanıcısı " +
                        $"{company.Name} firmasına " +
                        $"{companyRole?.Name ?? "rolsüz"} rolü ile bağlandı."
                };

                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();
            }

            TempData["CompanySuccess"] =
                $"{user.UserName} kullanıcısı {company.Name} firmasına bağlandı.";

            return RedirectToAction(
                "UserDetail",
                new { id = userId }
            );
        }

        [HttpGet]
        public async Task<IActionResult> Companies()
        {
            var companies = await _context.Companies
                .OrderBy(x => x.Name)
                .Select(x => new AdminCompanyViewModel
                {
                    CompanyId = x.CompanyId,

                    Name = x.Name,

                    IsActive = x.IsActive,

                    CreatedDate = x.CreatedDate,

                    UserCount = x.Users.Count,

                    RoleCount = x.CompanyRoles.Count
                })
                .ToListAsync();

            return View(companies);
        }

        [HttpGet]
        public async Task<IActionResult> CompanyDetail(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var company = await _context.Companies
                .FirstOrDefaultAsync(x => x.CompanyId == id);

            if (company == null)
            {
                return NotFound();
            }

            var users = await _context.Users
                .Where(x => x.CompanyId == id)
                .OrderBy(x => x.UserName)
                .ToListAsync();

            var roles = await _context.CompanyRoles
                .Where(x => x.CompanyId == id)
                .OrderBy(x => x.Name)
                .ToListAsync();

            var model = new AdminCompanyDetailViewModel
            {
                CompanyId = company.CompanyId,
                Name = company.Name,
                IsActive = company.IsActive,
                CreatedDate = company.CreatedDate,
                Users = users,
                Roles = roles
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateCompanyUser(string companyId)
        {
            if (string.IsNullOrWhiteSpace(companyId))
            {
                return NotFound();
            }

            var companyExists = await _context.Companies
                .AnyAsync(x =>
                    x.CompanyId == companyId &&
                    x.IsActive);

            if (!companyExists)
            {
                return NotFound();
            }

            var model = new CreateCompanyUserViewModel
            {
                CompanyId = companyId
            };

            ViewBag.CompanyRoles = await _context.CompanyRoles
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCompanyUser(
    CreateCompanyUserViewModel model)
        {
            async Task LoadCompanyRoles()
            {
                ViewBag.CompanyRoles = await _context.CompanyRoles
                    .Where(x =>
                        x.CompanyId == model.CompanyId &&
                        x.IsActive)
                    .OrderBy(x => x.Name)
                    .ToListAsync();
            }


            if (!ModelState.IsValid)
            {
                await LoadCompanyRoles();

                return View(model);
            }


            var company = await _context.Companies
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == model.CompanyId &&
                    x.IsActive);

            if (company == null)
            {
                return NotFound();
            }


            CompanyRole? companyRole = null;

            if (model.CompanyRoleId.HasValue)
            {
                companyRole = await _context.CompanyRoles
                    .FirstOrDefaultAsync(x =>
                        x.CompanyRoleId == model.CompanyRoleId.Value &&
                        x.CompanyId == model.CompanyId &&
                        x.IsActive);

                if (companyRole == null)
                {
                    ModelState.AddModelError(
                        nameof(model.CompanyRoleId),
                        "Seçilen rol bu firmaya ait değil."
                    );

                    await LoadCompanyRoles();

                    return View(model);
                }
            }


            var existingUserName =
                await _userManager.FindByNameAsync(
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


            var user = new AppUser
            {
                Name = model.Name.Trim(),

                Surname = model.Surname.Trim(),

                UserName = model.UserName.Trim(),

                Email = model.Email.Trim(),

                EmailConfirmed = false,

                CompanyId = model.CompanyId,

                CompanyRoleId = model.CompanyRoleId
            };


            var createResult =
                await _userManager.CreateAsync(user);


            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description
                    );
                }

                await LoadCompanyRoles();

                return View(model);
            }


            var roleResult =
                await _userManager.AddToRoleAsync(
                    user,
                    "User"
                );


            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                ModelState.AddModelError(
                    string.Empty,
                    "Kullanıcının sistem rolü atanamadı."
                );

                await LoadCompanyRoles();

                return View(model);
            }

            var invitationToken =
    await _userManager.GeneratePasswordResetTokenAsync(user);

            var invitationLink = Url.Action(
                "ResetPassword",
                "Login",
                new
                {
                    email = user.Email,
                    token = invitationToken,
                    isInvitation = true
                },
                Request.Scheme
            );

            if (string.IsNullOrWhiteSpace(invitationLink))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Davet bağlantısı oluşturulamadı."
                );

                await LoadCompanyRoles();

                return View(model);
            }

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




            TempData["CompanyUserSuccess"] =
                $"{user.UserName} kullanıcısı {company.Name} firmasına oluşturuldu.";


            return RedirectToAction(
                "CompanyDetail",
                new { id = model.CompanyId }
            );
        }
    }
}