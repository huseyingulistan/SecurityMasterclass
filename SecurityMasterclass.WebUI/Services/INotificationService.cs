namespace SecurityMasterclass.WebUI.Services
{
    public interface INotificationService
    {
        Task CreateAsync(
            string userId,
            string title,
            string message,
            string type = "System",
            string? targetUrl = null);
    }
}