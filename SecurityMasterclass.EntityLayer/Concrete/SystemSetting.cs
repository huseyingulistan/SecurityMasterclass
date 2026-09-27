namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class SystemSetting
    {
        public int SystemSettingId { get; set; }

        public string PlatformName { get; set; } =
            "SecurityMasterclass";

        public string PlatformDescription { get; set; } =
            "Secure Workspace";

        public string? SupportEmail { get; set; }

        public string TimeZone { get; set; } =
            "Europe/Istanbul";

        public bool AllowUserRegistration { get; set; } =
            true;

        public bool RequireEmailConfirmation { get; set; } =
            true;

        public bool MaintenanceMode { get; set; } =
            false;

        public DateTime UpdatedDate { get; set; } =
            DateTime.Now;
    }
}