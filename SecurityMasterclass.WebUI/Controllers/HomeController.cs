using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SecurityMasterclass.WebUI.Models;
using System.Diagnostics;

namespace SecurityMasterclass.WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ILogger<HomeController> logger)
        {
            _logger = logger;
        }


        // =========================================================
        // HOME
        // =========================================================

        [Authorize]
        public IActionResult Index()
        {
            return View();
        }


        // =========================================================
        // PRIVACY
        // =========================================================

        public IActionResult Privacy()
        {
            return View();
        }

        //// SADECE PRODUCTION ERROR TESTÝ ÝÇÝN - SONRA SÝLECEÐÝZ
        //[AllowAnonymous]
        //[HttpGet]
        //public IActionResult ErrorTest()
        //{
        //    throw new Exception(
        //        "TEST EXCEPTION - Bu mesaj kullanýcýya gösterilmemeli."
        //    );
        //}
        // =========================================================
        // PRODUCTION ERROR PAGE
        // =========================================================

        [AllowAnonymous]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            var exceptionFeature =
                HttpContext.Features
                    .Get<IExceptionHandlerPathFeature>();


            if (exceptionFeature?.Error != null)
            {
                _logger.LogError(
                    exceptionFeature.Error,
                    "Beklenmeyen uygulama hatasý oluþtu. Path: {Path}",
                    exceptionFeature.Path
                );
            }


            var model =
                new ErrorViewModel
                {
                    RequestId =
                        Activity.Current?.Id
                        ?? HttpContext.TraceIdentifier
                };


            return View(model);
        }
    }
}