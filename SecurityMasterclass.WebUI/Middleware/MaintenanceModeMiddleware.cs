using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;

namespace SecurityMasterclass.WebUI.Middleware
{
    public class MaintenanceModeMiddleware
    {
        private readonly RequestDelegate _next;

        public MaintenanceModeMiddleware(
            RequestDelegate next)
        {
            _next = next;
        }


        public async Task InvokeAsync(
            HttpContext context,
            Context dbContext)
        {
            // =====================================================
            // ADMIN HER ZAMAN GEÇEBİLSİN
            // =====================================================

            if (context.User.Identity?.IsAuthenticated == true &&
                context.User.IsInRole("Admin"))
            {
                await _next(context);
                return;
            }


            // =====================================================
            // BAKIM SAYFASINA İZİN VER
            // =====================================================

            var path =
                context.Request.Path;


            if (path.StartsWithSegments("/Maintenance") ||
                path.StartsWithSegments("/Login") ||
                path.StartsWithSegments("/css") ||
                path.StartsWithSegments("/js") ||
                path.StartsWithSegments("/lib"))
            {
                await _next(context);
                return;
            }


            // =====================================================
            // MAINTENANCE MODE
            // =====================================================

            try
            {
                var setting =
                    await dbContext.SystemSettings
                        .AsNoTracking()
                        .OrderBy(x => x.SystemSettingId)
                        .FirstOrDefaultAsync();


                if (setting?.MaintenanceMode == true)
                {
                    context.Response.Redirect(
                        "/Maintenance"
                    );

                    return;
                }
            }
            catch
            {
                // Ayar tablosu okunamazsa uygulamayı tamamen
                // kilitlemeyelim. Normal akış devam etsin.
            }


            await _next(context);
        }
    }
}