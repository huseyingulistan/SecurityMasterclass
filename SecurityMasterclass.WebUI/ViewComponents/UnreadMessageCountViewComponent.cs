using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.ViewComponents
{
    public class UnreadMessageCountViewComponent : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly Context _context;

        public UnreadMessageCountViewComponent(
            UserManager<AppUser> userManager,
            Context context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var currentUser =
                await _userManager.GetUserAsync(UserClaimsPrincipal);

            if (currentUser == null)
            {
                return Content("0");
            }

            var unreadCount = await _context.Messages.CountAsync(x =>
                x.ReceiverId == currentUser.Id &&
                !x.IsRead &&
                !x.IsDeletedByReceiver);

            return Content(unreadCount.ToString());
        }
    }
}