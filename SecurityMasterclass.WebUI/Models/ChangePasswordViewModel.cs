using System.ComponentModel.DataAnnotations;

namespace SecurityMasterclass.WebUI.Models
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Mevcut şifrenizi giriniz.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mevcut Şifre")]
        public string CurrentPassword { get; set; } = string.Empty;


        [Required(ErrorMessage = "Yeni şifrenizi giriniz.")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Yeni şifre en az 8 karakter olmalıdır.")]
        [Display(Name = "Yeni Şifre")]
        public string NewPassword { get; set; } = string.Empty;


        [Required(ErrorMessage = "Yeni şifrenizi tekrar giriniz.")]
        [DataType(DataType.Password)]
        [Compare(
            nameof(NewPassword),
            ErrorMessage = "Yeni şifreler birbiriyle eşleşmiyor."
        )]
        [Display(Name = "Yeni Şifre Tekrar")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}