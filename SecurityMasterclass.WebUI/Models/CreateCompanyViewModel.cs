using System.ComponentModel.DataAnnotations;

namespace SecurityMasterclass.WebUI.Models
{
    public class CreateCompanyViewModel
    {
        [Required(ErrorMessage = "Firma adı zorunludur.")]
        [MaxLength(150, ErrorMessage = "Firma adı en fazla 150 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;
    }
}