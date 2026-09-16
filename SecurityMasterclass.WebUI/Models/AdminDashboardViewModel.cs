using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.WebUI.Models
{
    public class AdminDashboardViewModel
    {
        // Genel sistem
        public int TotalUsers { get; set; }
        public int TotalMessages { get; set; }

        // Audit
        public int TotalAuditLogs { get; set; }

        // Security
        public int TotalSecurityEvents { get; set; }
        public int UnresolvedSecurityEvents { get; set; }
        public int HighOrCriticalEvents { get; set; }

        // Login istatistikleri
        public int SuccessfulLoginsLast24Hours { get; set; }
        public int FailedLoginsLast24Hours { get; set; }

        // Kilitli hesaplar
        public int LockedUsers { get; set; }

        // Son hareketler
        public List<SecurityEvent> RecentSecurityEvents { get; set; }
            = new List<SecurityEvent>();

        public List<AuditLog> RecentAuditLogs { get; set; }
            = new List<AuditLog>();

        public List<string> LoginChartLabels { get; set; } = new();

        public List<int> SuccessfulLoginChartData { get; set; } = new();

        public List<int> FailedLoginChartData { get; set; } = new();

        public int CriticalSecurityEventCount { get; set; }

        public int HighSecurityEventCount { get; set; }

        public int MediumSecurityEventCount { get; set; }

        public int LowSecurityEventCount { get; set; }

        public int SecurityHealthScore { get; set; }
    }
}