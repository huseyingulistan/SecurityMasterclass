using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Services;

namespace SecurityMasterclass.Tests
{
    public class NotificationServiceTests
    {
        [Fact]
        public async Task CreateAsync_WhenInAppNotificationsDisabled_DoesNotCreateNotification()
        {
            // Arrange
            var options =
                new DbContextOptionsBuilder<Context>()
                    .UseInMemoryDatabase(
                        databaseName: Guid.NewGuid().ToString()
                    )
                    .Options;

            await using var context =
                new Context(options);


            context.NotificationSettings.Add(
                new NotificationSetting
                {
                    EnableInAppNotifications = false,
                    EnableEmailNotifications = true,
                    EnableSecurityNotifications = true,
                    EnableMessageNotifications = true,
                    EnableSystemNotifications = true,
                    UpdatedDate = DateTime.Now
                }
            );

            await context.SaveChangesAsync();


            var notificationSettingsService =
                new NotificationSettingsService(context);

            var notificationService =
                new NotificationService(
                    context,
                    notificationSettingsService
                );


            // Act
            await notificationService.CreateAsync(
                "test-user-id",
                "Test Bildirimi",
                "Bu bildirim oluşmamalı.",
                "System",
                "/Home/Index"
            );


            // Assert
            var notificationCount =
                await context.Notifications.CountAsync();

            Assert.Equal(
                0,
                notificationCount
            );
        }

        [Fact]
        public async Task CreateAsync_WhenInAppNotificationsEnabled_CreatesNotification()
        {
            // Arrange
            var options =
                new DbContextOptionsBuilder<Context>()
                    .UseInMemoryDatabase(
                        databaseName: Guid.NewGuid().ToString()
                    )
                    .Options;

            await using var context =
                new Context(options);


            context.NotificationSettings.Add(
                new NotificationSetting
                {
                    EnableInAppNotifications = true,
                    EnableEmailNotifications = true,
                    EnableSecurityNotifications = true,
                    EnableMessageNotifications = true,
                    EnableSystemNotifications = true,
                    UpdatedDate = DateTime.Now
                }
            );

            await context.SaveChangesAsync();


            var notificationSettingsService =
                new NotificationSettingsService(context);

            var notificationService =
                new NotificationService(
                    context,
                    notificationSettingsService
                );


            // Act
            await notificationService.CreateAsync(
                "test-user-id",
                "Test Bildirimi",
                "Bu bildirim oluşturulmalı.",
                "System",
                "/Home/Index"
            );


            // Assert
            var notification =
                await context.Notifications
                    .FirstOrDefaultAsync();

            Assert.NotNull(notification);

            Assert.Equal(
                "test-user-id",
                notification.UserId
            );

            Assert.Equal(
                "Test Bildirimi",
                notification.Title
            );

            Assert.Equal(
                "System",
                notification.Type
            );

            Assert.False(
                notification.IsRead
            );

            Assert.Equal(
                "/Home/Index",
                notification.TargetUrl
            );
        }

        [Fact]
        public async Task CreateAsync_WhenSecurityNotificationsDisabled_DoesNotCreateSecurityNotification()
        {
            // Arrange
            var options =
                new DbContextOptionsBuilder<Context>()
                    .UseInMemoryDatabase(
                        databaseName: Guid.NewGuid().ToString()
                    )
                    .Options;

            await using var context =
                new Context(options);


            context.NotificationSettings.Add(
                new NotificationSetting
                {
                    EnableInAppNotifications = true,
                    EnableEmailNotifications = true,
                    EnableSecurityNotifications = false,
                    EnableMessageNotifications = true,
                    EnableSystemNotifications = true,
                    UpdatedDate = DateTime.Now
                }
            );

            await context.SaveChangesAsync();


            var notificationSettingsService =
                new NotificationSettingsService(context);

            var notificationService =
                new NotificationService(
                    context,
                    notificationSettingsService
                );


            // Act
            await notificationService.CreateAsync(
                "admin-user-id",
                "Güvenlik Uyarısı",
                "Bu security bildirimi oluşmamalı.",
                "Security",
                "/Admin/SecurityEvents"
            );


            // Assert
            var notificationCount =
                await context.Notifications.CountAsync();

            Assert.Equal(
                0,
                notificationCount
            );
        }

        [Fact]
        public async Task CreateAsync_WhenSystemNotificationsDisabled_DoesNotCreateSystemNotification()
        {
            // Arrange
            var options =
                new DbContextOptionsBuilder<Context>()
                    .UseInMemoryDatabase(
                        databaseName: Guid.NewGuid().ToString()
                    )
                    .Options;

            await using var context =
                new Context(options);


            context.NotificationSettings.Add(
                new NotificationSetting
                {
                    EnableInAppNotifications = true,
                    EnableEmailNotifications = true,
                    EnableSecurityNotifications = true,
                    EnableMessageNotifications = true,
                    EnableSystemNotifications = false,
                    UpdatedDate = DateTime.Now
                }
            );

            await context.SaveChangesAsync();


            var notificationSettingsService =
                new NotificationSettingsService(context);

            var notificationService =
                new NotificationService(
                    context,
                    notificationSettingsService
                );


            // Act
            await notificationService.CreateAsync(
                "test-user-id",
                "Sistem Bildirimi",
                "Bu sistem bildirimi oluşmamalı.",
                "System",
                "/SystemSettings/General"
            );


            // Assert
            var notificationCount =
                await context.Notifications.CountAsync();

            Assert.Equal(
                0,
                notificationCount
            );
        }
    }
}