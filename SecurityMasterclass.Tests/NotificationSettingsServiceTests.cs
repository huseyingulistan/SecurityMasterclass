using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.DataAccessLayer.Concrete;
using SecurityMasterclass.WebUI.Services;

namespace SecurityMasterclass.Tests
{
    public class NotificationSettingsServiceTests
    {
        [Fact]
        public async Task GetSettingsAsync_WhenNoRecordExists_ReturnsDefaultEnabledSettings()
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

            var service =
                new NotificationSettingsService(context);


            // Act
            var result =
                await service.GetSettingsAsync();


            // Assert
            Assert.NotNull(result);

            Assert.True(
                result.EnableInAppNotifications
            );

            Assert.True(
                result.EnableEmailNotifications
            );

            Assert.True(
                result.EnableSecurityNotifications
            );

            Assert.True(
                result.EnableMessageNotifications
            );

            Assert.True(
                result.EnableSystemNotifications
            );
        }

        [Fact]
        public async Task GetSettingsAsync_WhenRecordExists_ReturnsDatabaseSettings()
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

            var setting =
                new SecurityMasterclass.EntityLayer.Concrete.NotificationSetting
                {
                    EnableInAppNotifications = true,
                    EnableEmailNotifications = false,
                    EnableSecurityNotifications = true,
                    EnableMessageNotifications = false,
                    EnableSystemNotifications = true,
                    UpdatedDate = DateTime.Now
                };

            context.NotificationSettings.Add(setting);

            await context.SaveChangesAsync();


            var service =
                new NotificationSettingsService(context);


            // Act
            var result =
                await service.GetSettingsAsync();


            // Assert
            Assert.NotNull(result);

            Assert.True(
                result.EnableInAppNotifications
            );

            Assert.False(
                result.EnableEmailNotifications
            );

            Assert.True(
                result.EnableSecurityNotifications
            );

            Assert.False(
                result.EnableMessageNotifications
            );

            Assert.True(
                result.EnableSystemNotifications
            );
        }
    }
}