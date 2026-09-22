using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;

namespace SecurityMasterclass.WebUI.Authorization
{
    public class CompanyManagerHandler
        : AuthorizationHandler<CompanyManagerRequirement>
    {
        private readonly Context _context;

        public CompanyManagerHandler(Context context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            CompanyManagerRequirement requirement)
        {
            // Global Admin her zaman geçebilir.
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return;
            }

            var userId =
                context.User.FindFirstValue(
                    ClaimTypes.NameIdentifier
                );

            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            var user =
                await _context.Users
                    .Include(x => x.CompanyRole)
                    .FirstOrDefaultAsync(
                        x => x.Id == userId
                    );

            if (user == null)
            {
                return;
            }

            // Pasif kullanıcı şirket yönetemez.
            if (!user.IsActive)
            {
                return;
            }

            // Kullanıcı mutlaka bir şirkete bağlı olmalı.
            if (string.IsNullOrWhiteSpace(user.CompanyId))
            {
                return;
            }

            // CompanyRole bulunmalı.
            if (user.CompanyRole == null)
            {
                return;
            }

            // Rol aktif olmalı.
            if (!user.CompanyRole.IsActive)
            {
                return;
            }

            // Yönetim yetkisi olmalı.
            if (!user.CompanyRole.CanManageCompany)
            {
                return;
            }

            // Kullanıcının şirketi ile rolün şirketi aynı olmalı.
            if (user.CompanyRole.CompanyId != user.CompanyId)
            {
                return;
            }

            context.Succeed(requirement);
        }
    }
}