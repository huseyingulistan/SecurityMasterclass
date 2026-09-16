using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Models;

namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly Context _context;
        private readonly UserManager<AppUser> _userManager;


        public AdminController(
            Context context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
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

            var roles =
                await _userManager.GetRolesAsync(user);

            var availableRoles =
                await _context.Roles
                    .Where(x => x.Name != null)
                    .OrderBy(x => x.Name)
                    .Select(x => x.Name!)
                    .ToListAsync();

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
                    availableRoles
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
    }
}