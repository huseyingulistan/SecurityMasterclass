namespace SecurityMasterclass.WebUI.Models
{
    public class MaintenanceViewModel
    {
        public bool MaintenanceMode { get; set; }

        public bool DatabaseHealthy { get; set; }

        public bool EmailSystemEnabled { get; set; }

        public string EnvironmentName { get; set; } =
            "-";

        public DateTime CheckedDate { get; set; } =
            DateTime.Now;
    }
}