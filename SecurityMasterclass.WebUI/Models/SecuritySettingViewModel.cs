using System.ComponentModel.DataAnnotations;

namespace SecurityMasterclass.WebUI.Models
{
    public class SecuritySettingViewModel
    {
        // =====================================================
        // PASSWORD POLICY
        // =====================================================

        [Range(
            8,
            128,
            ErrorMessage = "Minimum şifre uzunluğu 8 ile 128 arasında olmalıdır."
        )]
        [Display(Name = "Minimum Şifre Uzunluğu")]
        public int MinimumPasswordLength { get; set; } = 8;


        [Display(Name = "Büyük Harf Zorunlu")]
        public bool RequireUppercase { get; set; } = true;


        [Display(Name = "Küçük Harf Zorunlu")]
        public bool RequireLowercase { get; set; } = true;


        [Display(Name = "Rakam Zorunlu")]
        public bool RequireDigit { get; set; } = true;


        [Display(Name = "Özel Karakter Zorunlu")]
        public bool RequireSpecialCharacter { get; set; } = true;


        // =====================================================
        // ACCOUNT LOCKOUT
        // =====================================================

        [Range(
            1,
            20,
            ErrorMessage = "Başarısız giriş limiti 1 ile 20 arasında olmalıdır."
        )]
        [Display(Name = "Başarısız Giriş Limiti")]
        public int MaxFailedAccessAttempts { get; set; } = 5;


        [Range(
            1,
            1440,
            ErrorMessage = "Hesap kilit süresi 1 ile 1440 dakika arasında olmalıdır."
        )]
        [Display(Name = "Hesap Kilit Süresi")]
        public int LockoutMinutes { get; set; } = 15;


        [Display(Name = "Yeni Kullanıcılarda Kilitleme Aktif")]
        public bool LockoutAllowedForNewUsers { get; set; } = true;


        // =====================================================
        // ACCOUNT SECURITY
        // =====================================================

        [Display(Name = "E-posta Doğrulaması Zorunlu")]
        public bool RequireConfirmedEmail { get; set; } = true;


        [Display(Name = "Benzersiz E-posta Zorunlu")]
        public bool RequireUniqueEmail { get; set; } = true;


        // =====================================================
        // SESSION SECURITY
        // =====================================================

        [Range(
            1,
            1440,
            ErrorMessage = "Güvenlik doğrulama aralığı 1 ile 1440 dakika arasında olmalıdır."
        )]
        [Display(Name = "Güvenlik Doğrulama Aralığı")]
        public int SecurityStampValidationMinutes { get; set; } = 1;
    }
}