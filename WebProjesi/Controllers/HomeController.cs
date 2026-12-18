using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IKlinikServisi _klinikServisi;
        private readonly IHizmetServisi _hizmetServisi;
        private readonly IVeterinerServisi _veterinerServisi;

        public HomeController(
            ILogger<HomeController> logger,
            IKlinikServisi klinikServisi,
            IHizmetServisi hizmetServisi,
            IVeterinerServisi veterinerServisi)
        {
            _logger = logger;
            _klinikServisi = klinikServisi;
            _hizmetServisi = hizmetServisi;
            _veterinerServisi = veterinerServisi;
        }

        public async Task<IActionResult> Index()
        {
            var klinikler = await _klinikServisi.GetKliniklerAsync();
            var hizmetler = await _hizmetServisi.GetHizmetlerAsync();
            var veterinerler = await _veterinerServisi.VeterinerleriGetirAsync();

            var model = new HomeViewModel
            {
                KlinikSayisi = klinikler.Count,
                VeterinerSayisi = veterinerler.Count,
                HizmetSayisi = hizmetler.Count,
                Klinikler = klinikler.OrderBy(k => k.KlinikAdi).ToList()
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
