namespace SecurityMasterclass.WebUI.Models
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; }

        public string Token { get; set; }

        public string NewPassword { get; set; }

        public string ConfirmPassword { get; set; }

        public bool IsInvitation { get; set; }

        public string UserId { get; set; } = string.Empty;
    }
}