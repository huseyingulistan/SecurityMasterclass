using System.ComponentModel.DataAnnotations;

namespace SecurityMasterclass.WebUI.Models
{
    public class CreateCompanyRoleViewModel
    {
        [Required]
        public string CompanyId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rol adı zorunludur.")]
        [MaxLength(100, ErrorMessage = "Rol adı en fazla 100 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Description { get; set; }

        public bool CanManageCompany { get; set; }
    }
}