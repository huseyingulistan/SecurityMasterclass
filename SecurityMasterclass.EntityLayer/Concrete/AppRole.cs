using Microsoft.AspNetCore.Identity;

namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class AppRole : IdentityRole
    {
        public string? CompanyId { get; set; }

        public string? Description { get; set; }

        public bool IsSystemRole { get; set; }
    }
}