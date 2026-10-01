using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.ViewComponents
{
    public class UnreadNotificationCountViewComponent : ViewComponent
    {
        private readonly Context _context;
        private readonly UserManager<AppUser> _userManager;

        public UnreadNotificationCountViewComponent(
            Context context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var currentUser =
                await _userManager.GetUserAsync(
                    HttpContext.User
                );

            if (currentUser == null)
            {
                return Content("0");
            }

            var unreadCount =
                await _context.Notifications
                    .AsNoTracking()
                    .CountAsync(x =>
                        x.UserId == currentUser.Id &&
                        !x.IsRead
                    );

            if (unreadCount == 0)
            {
                return Content(string.Empty);
            }

            return Content(
                unreadCount.ToString()
            );
        }
    }
}