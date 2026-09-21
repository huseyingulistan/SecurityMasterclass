using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Models
{
    public class CompanyUserDetailViewModel
    {
        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public int? CompanyRoleId { get; set; }

        public bool IsActive { get; set; }

        public List<CompanyRole> AvailableRoles { get; set; } = new();
    }
}