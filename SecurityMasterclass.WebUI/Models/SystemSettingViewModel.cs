using System.ComponentModel.DataAnnotations;

namespace SecurityMasterclass.WebUI.Models
{
    public class SystemSettingViewModel
    {
        public int SystemSettingId { get; set; }


        [Required(ErrorMessage = "Platform adı zorunludur.")]
        [Display(Name = "Platform Adı")]
        public string PlatformName { get; set; } =
            "SecurityMasterclass";


        [Required(ErrorMessage = "Platform açıklaması zorunludur.")]
        [Display(Name = "Platform Açıklaması")]
        public string PlatformDescription { get; set; } =
            "Secure Workspace";


        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "Destek E-posta Adresi")]
        public string? SupportEmail { get; set; }


        [Required(ErrorMessage = "Saat dilimi seçilmelidir.")]
        [Display(Name = "Saat Dilimi")]
        public string TimeZone { get; set; } =
            "Europe/Istanbul";


        [Display(Name = "Kullanıcı Kaydına İzin Ver")]
        public bool AllowUserRegistration { get; set; } =
            true;


        [Display(Name = "E-posta Doğrulaması Zorunlu")]
        public bool RequireEmailConfirmation { get; set; } =
            true;


        [Display(Name = "Bakım Modu")]
        public bool MaintenanceMode { get; set; } =
            false;
    }
}