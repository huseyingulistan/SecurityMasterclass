namespace SecurityMasterclass.WebUI.Models
{
    public class SystemInformationViewModel
    {
        public string ApplicationName { get; set; } =
            "SecurityMasterclass";

        public string ApplicationVersion { get; set; } =
            "-";

        public string EnvironmentName { get; set; } =
            "-";

        public string FrameworkVersion { get; set; } =
            "-";

        public string OperatingSystem { get; set; } =
            "-";

        public string MachineName { get; set; } =
            "-";

        public string DatabaseStatus { get; set; } =
            "Kontrol Ediliyor";

        public string DatabaseName { get; set; } =
            "-";

        public DateTime ServerTime { get; set; } =
            DateTime.Now;
    }
}