using System.ComponentModel.DataAnnotations;

namespace SecurityMasterclass.WebUI.Models
{
    public class CreateMessageViewModel
    {
        [Required(ErrorMessage = "Alıcı kullanıcı adı zorunludur.")]
        public string ReceiverUserName { get; set; }

        [Required(ErrorMessage = "Konu alanı zorunludur.")]
        [StringLength(150, ErrorMessage = "Konu en fazla 150 karakter olabilir.")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Mesaj içeriği boş bırakılamaz.")]
        [StringLength(5000, ErrorMessage = "Mesaj en fazla 5000 karakter olabilir.")]
        public string Content { get; set; }
    }
}