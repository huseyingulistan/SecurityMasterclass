using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Models;
using SecurityMasterclass.WebUI.Services;

namespace SecurityMasterclass.WebUI.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;

        public RegisterController(
            UserManager<AppUser> userManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(RegisterViewModel model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError(
                    "ConfirmPassword",
                    "Şifreler eşleşmiyor."
                );

                return View(model);
            }

            var appUser = new AppUser
            {
                Name = model.Name,
                Surname = model.Surname,
                UserName = model.UserName,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(
                appUser,
                model.Password
            );

            if (result.Succeeded)
            {
                // Yeni kayıt olan kullanıcıya otomatik User rolü veriyoruz.
                await _userManager.AddToRoleAsync(appUser, "User");

                // Email doğrulama tokenı oluşturuyoruz.
                var token =
                    await _userManager.GenerateEmailConfirmationTokenAsync(appUser);

                // Doğrulama linkini oluşturuyoruz.
                var confirmationLink = Url.Action(
                    "ConfirmEmail",
                    "Register",
                    new
                    {
                        userId = appUser.Id,
                        token = token
                    },
                    Request.Scheme
                );

                // Doğrulama mailini gönderiyoruz.
                await _emailService.SendEmailAsync(
                    appUser.Email!,
                    "Email Adresinizi Doğrulayın",
                    $"<h3>Hesabınızı doğrulayın</h3>" +
                    $"<p>Email adresinizi doğrulamak için aşağıdaki bağlantıya tıklayın:</p>" +
                    $"<a href='{confirmationLink}'>Email Adresimi Doğrula</a>"
                );

                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(
            string userId,
            string token)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            var result =
                await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
            {
                return Content("Email adresiniz başarıyla doğrulandı.");
            }

            return Content("Email doğrulama işlemi başarısız.");
        }
    }
}