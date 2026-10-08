using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Services;

namespace SecurityMasterclass.Tests
{
    public class DynamicPasswordValidatorTests
    {
        [Fact]
        public async Task ValidateAsync_WhenPasswordIsShorterThanMinimum_ReturnsFailed()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MinimumPasswordLength = 10,

                    // Bu testte sadece uzunluğu test ediyoruz.
                    RequireUppercase = false,
                    RequireLowercase = false,
                    RequireDigit = false,
                    RequireSpecialCharacter = false
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var validator =
                new DynamicPasswordValidator(
                    securitySettingsServiceMock.Object
                );


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManager =
                new UserManager<AppUser>(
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


            var user =
                new AppUser();


            // 8 karakter
            var password =
                "Ab1!5678";


            // Act
            var result =
                await validator.ValidateAsync(
                    userManager,
                    user,
                    password
                );


            // Assert
            Assert.False(
                result.Succeeded
            );

            Assert.Contains(
                result.Errors,
                error =>
                    error.Code ==
                    "PasswordTooShort"
            );
        }

        [Fact]
        public async Task ValidateAsync_WhenUppercaseIsRequiredAndMissing_ReturnsFailed()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MinimumPasswordLength = 8,
                    RequireUppercase = true,
                    RequireLowercase = false,
                    RequireDigit = false,
                    RequireSpecialCharacter = false
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var validator =
                new DynamicPasswordValidator(
                    securitySettingsServiceMock.Object
                );


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManager =
                new UserManager<AppUser>(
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


            var user =
                new AppUser();


            // Büyük harf yok
            var password =
                "abcdef12!";


            // Act
            var result =
                await validator.ValidateAsync(
                    userManager,
                    user,
                    password
                );


            // Assert
            Assert.False(
                result.Succeeded
            );

            Assert.Contains(
                result.Errors,
                error =>
                    error.Code ==
                    "PasswordRequiresUpper"
            );
        }

        [Fact]
        public async Task ValidateAsync_WhenLowercaseIsRequiredAndMissing_ReturnsFailed()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MinimumPasswordLength = 8,
                    RequireUppercase = false,
                    RequireLowercase = true,
                    RequireDigit = false,
                    RequireSpecialCharacter = false
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var validator =
                new DynamicPasswordValidator(
                    securitySettingsServiceMock.Object
                );


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManager =
                new UserManager<AppUser>(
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


            var user =
                new AppUser();


            // Küçük harf yok
            var password =
                "ABCDEF12!";


            // Act
            var result =
                await validator.ValidateAsync(
                    userManager,
                    user,
                    password
                );


            // Assert
            Assert.False(
                result.Succeeded
            );

            Assert.Contains(
                result.Errors,
                error =>
                    error.Code ==
                    "PasswordRequiresLower"
            );
        }

        [Fact]
        public async Task ValidateAsync_WhenDigitIsRequiredAndMissing_ReturnsFailed()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MinimumPasswordLength = 8,
                    RequireUppercase = false,
                    RequireLowercase = false,
                    RequireDigit = true,
                    RequireSpecialCharacter = false
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var validator =
                new DynamicPasswordValidator(
                    securitySettingsServiceMock.Object
                );


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManager =
                new UserManager<AppUser>(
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


            var user =
                new AppUser();


            // Rakam yok
            var password =
                "Abcdefgh!";


            // Act
            var result =
                await validator.ValidateAsync(
                    userManager,
                    user,
                    password
                );


            // Assert
            Assert.False(
                result.Succeeded
            );

            Assert.Contains(
                result.Errors,
                error =>
                    error.Code ==
                    "PasswordRequiresDigit"
            );
        }

        [Fact]
        public async Task ValidateAsync_WhenSpecialCharacterIsRequiredAndMissing_ReturnsFailed()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MinimumPasswordLength = 8,
                    RequireUppercase = false,
                    RequireLowercase = false,
                    RequireDigit = false,
                    RequireSpecialCharacter = true
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var validator =
                new DynamicPasswordValidator(
                    securitySettingsServiceMock.Object
                );


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManager =
                new UserManager<AppUser>(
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


            var user =
                new AppUser();


            // Özel karakter yok
            var password =
                "Abcdef12";


            // Act
            var result =
                await validator.ValidateAsync(
                    userManager,
                    user,
                    password
                );


            // Assert
            Assert.False(
                result.Succeeded
            );

            Assert.Contains(
                result.Errors,
                error =>
                    error.Code ==
                    "PasswordRequiresNonAlphanumeric"
            );
        }

        [Fact]
        public async Task ValidateAsync_WhenPasswordMeetsAllRequirements_ReturnsSuccess()
        {
            // Arrange
            var securitySettings =
                new SecuritySetting
                {
                    MinimumPasswordLength = 8,
                    RequireUppercase = true,
                    RequireLowercase = true,
                    RequireDigit = true,
                    RequireSpecialCharacter = true
                };


            var securitySettingsServiceMock =
                new Mock<ISecuritySettingsService>();


            securitySettingsServiceMock
                .Setup(x => x.GetAsync())
                .ReturnsAsync(securitySettings);


            var validator =
                new DynamicPasswordValidator(
                    securitySettingsServiceMock.Object
                );


            var userStore =
                new Mock<IUserStore<AppUser>>();


            var userManager =
                new UserManager<AppUser>(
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


            var user =
                new AppUser();


            // Tüm kuralları karşılıyor
            var password =
                "Abcdef12!";


            // Act
            var result =
                await validator.ValidateAsync(
                    userManager,
                    user,
                    password
                );


            // Assert
            Assert.True(
                result.Succeeded
            );

            Assert.Empty(
                result.Errors
            );
        }
    }
}