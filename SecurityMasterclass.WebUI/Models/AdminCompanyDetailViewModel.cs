using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Models
{
    public class AdminCompanyDetailViewModel
    {
        public string CompanyId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public List<AppUser> Users { get; set; } = new();

        public List<CompanyRole> Roles { get; set; } = new();
    }
}