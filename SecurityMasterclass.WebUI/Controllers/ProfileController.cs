using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecurityMasterclass.EntityLayer.Concrete;
using SecurityMasterclass.WebUI.Models;

namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;


        public ProfileController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        // =====================================================
        // PROFILE
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user =
                await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }


            var model =
                new ProfileViewModel
                {
                    Name =
                        user.Name,

                    Surname =
                        user.Surname,

                    UserName =
                        user.UserName,

                    Email =
                        user.Email
                };


            return View(model);
        }


        // =====================================================
        // EDIT PROFILE - GET
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user =
                await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }


            var model =
                new ProfileUpdateViewModel
                {
                    Name =
                        user.Name,

                    Surname =
                        user.Surname,

                    UserName =
                        user.UserName,

                    Email =
                        user.Email
                };


            return View(model);
        }


        // =====================================================
        // EDIT PROFILE - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            ProfileUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var user =
                await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }


            user.Name =
                model.Name;

            user.Surname =
                model.Surname;

            user.UserName =
                model.UserName;

            user.Email =
                model.Email;


            var result =
                await _userManager.UpdateAsync(user);


            if (result.Succeeded)
            {
                // Kullanıcı adı gibi bilgiler değiştiyse
                // mevcut authentication cookie güncellensin.
                await _signInManager
                    .RefreshSignInAsync(user);


                TempData["SuccessMessage"] =
                    "Profil bilgileriniz başarıyla güncellendi.";


                return RedirectToAction(
                    nameof(Index)
                );
            }


            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    "",
                    error.Description
                );
            }


            return View(model);
        }


        // =====================================================
        // CHANGE PASSWORD - GET
        // =====================================================

        [HttpGet]
        public IActionResult ChangePassword()
        {
            var model =
                new ChangePasswordViewModel();


            return View(model);
        }


        // =====================================================
        // CHANGE PASSWORD - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var user =
                await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }


            var result =
                await _userManager.ChangePasswordAsync(
                    user,
                    model.CurrentPassword,
                    model.NewPassword
                );


            if (result.Succeeded)
            {
                // Password değişince security stamp değişebilir.
                // Kullanıcının mevcut oturumunu yeniliyoruz.
                await _signInManager
                    .RefreshSignInAsync(user);


                TempData["SuccessMessage"] =
                    "Şifreniz başarıyla değiştirildi.";


                return RedirectToAction(
                    nameof(Index)
                );
            }


            foreach (var error in result.Errors)
            {
                if (error.Code == "PasswordMismatch")
                {
                    ModelState.AddModelError(
                        nameof(model.CurrentPassword),
                        "Mevcut şifreniz hatalı."
                    );

                    continue;
                }


                ModelState.AddModelError(
                    "",
                    error.Description
                );
            }


            return View(model);
        }
    }
}