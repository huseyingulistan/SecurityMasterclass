using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Services;

namespace SecurityMasterclass.Tests
{
    public class DynamicLockoutServiceTests
    {
        [Fact]
        public async Task RegisterFailedAttemptAsync_WhenLimitReached_LocksUser()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MaxFailedAccessAttempts = 3,
                    LockoutMinutes = 15
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManagerMock =
                new Mock<UserManager<AppUser>>(
                    userStore.Object,
                    Options.Create(
                        new IdentityOptions()
                    ),
                    new PasswordHasher<AppUser>(),
                    Array.Empty<IUserValidator<AppUser>>(),
                    Array.Empty<IPasswordValidator<AppUser>>(),
                    new UpperInvariantLookupNormalizer(),
                    new IdentityErrorDescriber(),
                    null!,
                    NullLogger<UserManager<AppUser>>.Instance
                );


            userManagerMock
                .Setup(x => x.UpdateAsync(
                    It.IsAny<AppUser>()
                ))
                .ReturnsAsync(
                    IdentityResult.Success
                );


            var service =
                new DynamicLockoutService(
                    userManagerMock.Object,
                    securitySettingsServiceMock.Object
                );


            var user =
                new AppUser
                {
                    LockoutEnabled = true,

                    // Limit 3.
                    // Kullanıcı daha önce 2 kez hata yapmış.
                    AccessFailedCount = 2
                };


            var beforeLock =
                DateTimeOffset.UtcNow;


            // Act
            await service.RegisterFailedAttemptAsync(
                user
            );


            // Assert
            Assert.Equal(
                0,
                user.AccessFailedCount
            );


            Assert.NotNull(
                user.LockoutEnd
            );


            Assert.True(
                user.LockoutEnd >
                beforeLock
            );


            Assert.True(
                user.LockoutEnd >=
                beforeLock.AddMinutes(14)
            );


            userManagerMock.Verify(
                x => x.UpdateAsync(user),
                Times.Once
            );
        }

        [Fact]
        public async Task RegisterFailedAttemptAsync_WhenLimitNotReached_IncrementsFailedCountWithoutLocking()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MaxFailedAccessAttempts = 3,
                    LockoutMinutes = 15
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManagerMock =
                new Mock<UserManager<AppUser>>(
                    userStore.Object,
                    Options.Create(
                        new IdentityOptions()
                    ),
                    new PasswordHasher<AppUser>(),
                    Array.Empty<IUserValidator<AppUser>>(),
                    Array.Empty<IPasswordValidator<AppUser>>(),
                    new UpperInvariantLookupNormalizer(),
                    new IdentityErrorDescriber(),
                    null!,
                    NullLogger<UserManager<AppUser>>.Instance
                );


            userManagerMock
                .Setup(x => x.UpdateAsync(
                    It.IsAny<AppUser>()
                ))
                .ReturnsAsync(
                    IdentityResult.Success
                );


            var service =
                new DynamicLockoutService(
                    userManagerMock.Object,
                    securitySettingsServiceMock.Object
                );


            var user =
                new AppUser
                {
                    LockoutEnabled = true,
                    AccessFailedCount = 1,
                    LockoutEnd = null
                };


            // Act
            await service.RegisterFailedAttemptAsync(
                user
            );


            // Assert
            Assert.Equal(
                2,
                user.AccessFailedCount
            );


            Assert.Null(
                user.LockoutEnd
            );


            userManagerMock.Verify(
                x => x.UpdateAsync(user),
                Times.Once
            );
        }

        [Fact]
        public async Task RegisterFailedAttemptAsync_WhenLockoutDisabled_DoesNothing()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MaxFailedAccessAttempts = 3,
                    LockoutMinutes = 15
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManagerMock =
                new Mock<UserManager<AppUser>>(
                    userStore.Object,
                    Options.Create(
                        new IdentityOptions()
                    ),
                    new PasswordHasher<AppUser>(),
                    Array.Empty<IUserValidator<AppUser>>(),
                    Array.Empty<IPasswordValidator<AppUser>>(),
                    new UpperInvariantLookupNormalizer(),
                    new IdentityErrorDescriber(),
                    null!,
                    NullLogger<UserManager<AppUser>>.Instance
                );


            var service =
                new DynamicLockoutService(
                    userManagerMock.Object,
                    securitySettingsServiceMock.Object
                );


            var user =
                new AppUser
                {
                    LockoutEnabled = false,
                    AccessFailedCount = 2,
                    LockoutEnd = null
                };


            // Act
            await service.RegisterFailedAttemptAsync(
                user
            );


            // Assert
            Assert.Equal(
                2,
                user.AccessFailedCount
            );


            Assert.Null(
                user.LockoutEnd
            );


            userManagerMock.Verify(
                x => x.UpdateAsync(
                    It.IsAny<AppUser>()
                ),
                Times.Never
            );
        }

        [Fact]
        public async Task ResetFailedAttemptsAsync_WhenFailedCountExists_ResetsToZero()
        {
            // Arrange
            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManagerMock =
                new Mock<UserManager<AppUser>>(
                    userStore.Object,
                    Options.Create(
                        new IdentityOptions()
                    ),
                    new PasswordHasher<AppUser>(),
                    Array.Empty<IUserValidator<AppUser>>(),
                    Array.Empty<IPasswordValidator<AppUser>>(),
                    new UpperInvariantLookupNormalizer(),
                    new IdentityErrorDescriber(),
                    null!,
                    NullLogger<UserManager<AppUser>>.Instance
                );


            userManagerMock
                .Setup(x => x.UpdateAsync(
                    It.IsAny<AppUser>()
                ))
                .ReturnsAsync(
                    IdentityResult.Success
                );


            var service =
                new DynamicLockoutService(
                    userManagerMock.Object,
                    securitySettingsServiceMock.Object
                );


            var user =
                new AppUser
                {
                    AccessFailedCount = 3
                };


            // Act
            await service.ResetFailedAttemptsAsync(
                user
            );


            // Assert
            Assert.Equal(
                0,
                user.AccessFailedCount
            );


            userManagerMock.Verify(
                x => x.UpdateAsync(user),
                Times.Once
            );
        }
    }
}