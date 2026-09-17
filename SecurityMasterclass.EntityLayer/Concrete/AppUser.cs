using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        [MaxLength(450)]
        public string? CompanyId { get; set; }

        public Company? Company { get; set; }

        public int? CompanyRoleId { get; set; }

        public CompanyRole? CompanyRole { get; set; }

        public bool IsActive { get; set; } = true;
    }
}