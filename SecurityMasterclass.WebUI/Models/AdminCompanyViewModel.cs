namespace SecurityMasterclass.WebUI.Models
{
    public class AdminCompanyViewModel
    {
        public string CompanyId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public int UserCount { get; set; }

        public int RoleCount { get; set; }
    }
}