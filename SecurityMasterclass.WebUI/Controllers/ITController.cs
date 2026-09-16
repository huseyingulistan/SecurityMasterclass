using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecurityMasterclass.WebUI.Controllers
{
    [Authorize(Policy = "ITDepartment")]
    public class ITController : Controller
    {
        public IActionResult Index()
        {
            return Content("IT departmanı sayfasına hoş geldiniz.");
        }
    }
}