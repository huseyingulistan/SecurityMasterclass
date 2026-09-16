namespace SecurityMasterclass.WebUI.Models
{
    public class AdminUserViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public bool EmailConfirmed { get; set; }

        public bool IsLocked { get; set; }

        public int AccessFailedCount { get; set; }
    }
}