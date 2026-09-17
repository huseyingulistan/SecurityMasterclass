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
            // Global sistem Admin'i her zaman yetkilidir.
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return;
            }

            var userId = context.User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            var user = await _context.Users
                .Include(x => x.CompanyRole)
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user?.CompanyRole == null)
            {
                return;
            }

            if (user.CompanyRole.IsActive &&
    user.CompanyRole.CanManageCompany &&
    user.CompanyRole.CompanyId == user.CompanyId)
            {
                context.Succeed(requirement);
            }
        }
    }
}