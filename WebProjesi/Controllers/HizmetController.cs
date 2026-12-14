using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Controllers
{
    public class HizmetController : Controller
    {
        private readonly IHizmetServisi _hizmetServisi;
        private readonly IKlinikServisi _klinikServisi;
        public HizmetController(IHizmetServisi hizmetServisi, IKlinikServisi klinikServisi)
        {
            _hizmetServisi = hizmetServisi;
            _klinikServisi = klinikServisi;
        }

        public async Task<IActionResult> Index()
        {
            var hizmetler = await _hizmetServisi.GetHizmetlerAsync();
            return View(hizmetler);
        }

        private async Task DropDownlariDoldur()     //kliniklere hizmet eklerken elde var olanları dropdowna koyar 
        {
            var klinikler = await _klinikServisi.GetKliniklerAsync();
            ViewBag.Klinikler = new SelectList(klinikler, "KlinikId", "KlinikAdi");

            var mevcutHizmetler = await _hizmetServisi.GetHizmetlerAsync();
            ViewBag.MevcutHizmetler = mevcutHizmetler.DistinctBy(h => h.HizmetAdi).ToList();
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HizmetEkle()
        {
            await DropDownlariDoldur();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HizmetKaydet(Hizmet hizmet)
        {
            ModelState.Remove("Klinik"); //kliniği formda girmiyoruz o yüzden model state'den çıkartıyoruz

            if (ModelState.IsValid)
            {
                await _hizmetServisi.HizmetEkleAsync(hizmet);
                return RedirectToAction("Index");
            }
            await DropDownlariDoldur();
            return View("HizmetEkle", hizmet);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HizmetGuncelle(int id)
        {
            var hizmet = await _hizmetServisi.GetHizmetByIdAsync(id);
            if (hizmet == null)
            {
                return NotFound();
            }
            await DropDownlariDoldur();
            return View(hizmet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HizmetGuncelle(Hizmet hizmet)
        {
            ModelState.Remove("Klinik"); //kliniği formda girmiyoruz o yüzden model state'den çıkartıyoruz
            if (ModelState.IsValid)
            {
                await _hizmetServisi.HizmetGuncelleAsync(hizmet);
                return RedirectToAction("Index");
            }
            await DropDownlariDoldur();
            return View(hizmet);
        }

        // Tüm kullanıcılar hizmet detayını görebilir
        [HttpGet]
        public async Task<IActionResult> HizmetDetay(int id)
        {
            var hizmet = await _hizmetServisi.GetHizmetByIdAsync(id);
            if (hizmet == null)
            {
                return NotFound();
            }

            return View(hizmet);
        }

        // Silme onay sayfasını açar (HizmetSil.cshtml)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HizmetSil(int id)
        {
            var hizmet = await _hizmetServisi.GetHizmetByIdAsync(id);
            if (hizmet == null)
            {
                return NotFound();
            }

            return View(hizmet);
        }

        // Onay butonuna basıldığında kaydı veritabanından siler
        [HttpPost, ActionName("HizmetSil")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> HizmetSilOnay(int id)
        {
            await _hizmetServisi.HizmetSilAsync(id);
            return RedirectToAction("Index");
        }
    }
}
