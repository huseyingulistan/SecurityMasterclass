using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.WebUI.Models;

namespace SecurityMasterclass.WebUI.ViewComponents
{
    public class ApplicationBrandViewComponent : ViewComponent
    {
        private readonly Context _context;


        public ApplicationBrandViewComponent(Context context)
        {
            _context = context;
        }


        public async Task<IViewComponentResult> InvokeAsync()
        {
            var setting =
                await _context.SystemSettings
                    .AsNoTracking()
                    .OrderBy(x => x.SystemSettingId)
                    .FirstOrDefaultAsync();


            var model =
                new SystemSettingViewModel
                {
                    PlatformName =
                        setting?.PlatformName
                        ?? "SecurityMasterclass",

                    PlatformDescription =
                        setting?.PlatformDescription
                        ?? "Secure Workspace"
                };


            return View(model);
        }
    }
}