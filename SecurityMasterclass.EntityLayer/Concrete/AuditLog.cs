namespace SecurityMasterclass.EntityLayer.Concrete
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string ControllerName { get; set; } = string.Empty;

        public string IpAddress { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public bool IsSuccess { get; set; }

        public string? Description { get; set; }
    }
}