using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly Context _context;
        private readonly UserManager<AppUser> _userManager;

        public NotificationController(
            Context context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        // =========================================================
        // NOTIFICATION CENTER
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }


            var notifications =
                await _context.Notifications
                    .AsNoTracking()
                    .Where(x =>
                        x.UserId == currentUser.Id)
                    .OrderByDescending(x =>
                        x.CreatedDate)
                    .ToListAsync();


            return View(notifications);
        }


        // =========================================================
        // MARK AS READ
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }


            var notification =
                await _context.Notifications
                    .FirstOrDefaultAsync(x =>

                        x.NotificationId == id

                        && x.UserId ==
                           currentUser.Id
                    );


            if (notification == null)
            {
                return NotFound();
            }


            notification.IsRead = true;

            await _context.SaveChangesAsync();


            if (!string.IsNullOrWhiteSpace(
                notification.TargetUrl))
            {
                return Redirect(
                    notification.TargetUrl
                );
            }


            return RedirectToAction(
                nameof(Index)
            );
        }


        // =========================================================
        // MARK ALL AS READ
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var currentUser =
                await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Unauthorized();
            }

            var unreadNotifications =
                await _context.Notifications
                    .Where(x =>
                        x.UserId == currentUser.Id &&
                        !x.IsRead)
                    .ToListAsync();

            if (unreadNotifications.Any())
            {
                foreach (var notification in unreadNotifications)
                {
                    notification.IsRead = true;
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(
                nameof(Index)
            );
        }

    }
}