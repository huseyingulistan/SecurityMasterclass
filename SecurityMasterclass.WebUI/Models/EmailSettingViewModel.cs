using System.ComponentModel.DataAnnotations;

namespace SecurityMasterclass.WebUI.Models
{
    public class EmailSettingViewModel
    {
        [Required(ErrorMessage = "SMTP sunucu adresi zorunludur.")]
        [Display(Name = "SMTP Sunucusu")]
        public string Host { get; set; } =
            "smtp.gmail.com";


        [Range(1, 65535, ErrorMessage = "Port 1 ile 65535 arasında olmalıdır.")]
        [Display(Name = "SMTP Port")]
        public int Port { get; set; } =
            587;


        [Required(ErrorMessage = "Gönderen e-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "Gönderen E-posta")]
        public string SenderEmail { get; set; } =
            string.Empty;


        [Required(ErrorMessage = "Gönderen adı zorunludur.")]
        [StringLength(
            100,
            ErrorMessage = "Gönderen adı en fazla 100 karakter olabilir."
        )]
        [Display(Name = "Gönderen Adı")]
        public string SenderName { get; set; } =
            "SecurityMasterclass";


        [Display(Name = "SSL Kullan")]
        public bool EnableSsl { get; set; } =
            true;


        [Display(Name = "E-posta Sistemi Aktif")]
        public bool IsEnabled { get; set; } =
            true;
    }
}