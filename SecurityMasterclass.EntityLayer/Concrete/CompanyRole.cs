using System.ComponentModel.DataAnnotations;

namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class CompanyRole
    {
        public int CompanyRoleId { get; set; }

        public string CompanyId { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public Company? Company { get; set; }

        public bool CanManageCompany { get; set; }
    }
}