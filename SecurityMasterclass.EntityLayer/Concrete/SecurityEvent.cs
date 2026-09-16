namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class SecurityEvent
    {
        public int SecurityEventId { get; set; }

        public string? UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string EventType { get; set; } = string.Empty;

        public string Severity { get; set; } = string.Empty;

        public string IpAddress { get; set; } = string.Empty;

        public string? RequestPath { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public bool IsResolved { get; set; }

        public DateTime? ResolvedDate { get; set; }
    }
}