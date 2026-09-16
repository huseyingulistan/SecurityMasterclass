using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Models
{
    public class AdminUserDetailViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public bool EmailConfirmed { get; set; }

        public bool IsLocked { get; set; }

        public int AccessFailedCount { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }

        public List<string> AvailableRoles { get; set; } = new();


        // Firma bilgileri

        public string? CompanyId { get; set; }

        public string CompanyName { get; set; } = string.Empty;


        // Firma içi rol bilgileri

        public int? CompanyRoleId { get; set; }

        public string CompanyRoleName { get; set; } = string.Empty;


        // Seçim listeleri

        public List<Company> AvailableCompanies { get; set; } = new();

        public List<CompanyRole> AvailableCompanyRoles { get; set; } = new();
    }
}