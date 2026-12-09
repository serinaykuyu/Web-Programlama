using Microsoft.AspNetCore.Mvc;

namespace WebProjesi.Controllers
{
    public class HesapController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
    }
}
