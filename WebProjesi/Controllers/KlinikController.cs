using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProjesi.Data;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Controllers
{
    //CRUD'a uygun olması için Create, Read, Update ve Delete işlemleri klinik için var olmalı
    public class KlinikController : Controller
    {
        private readonly IKlinikServisi klinikServisi;

        public KlinikController(IKlinikServisi klinikServisi)
        {
            this.klinikServisi = klinikServisi;
        }

        public async Task<IActionResult> Index()
        {
            var klinikler = await klinikServisi.GetKliniklerAsync();
            return View(klinikler);
        }

        [Authorize(Roles = "Admin")]    //sadece adminler klinik ekleyebilir
        public IActionResult KlinikEkle()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikKaydet(Klinik klinik)    //formdan gelen bilgileri veritabanına kaydetmek için kullanılır
        {
            if (klinik.AcilisSaati.HasValue && klinik.KapanisSaati.HasValue && klinik.AcilisSaati >= klinik.KapanisSaati)
            {
                ModelState.AddModelError("KapanisSaati", "Kapanış saati açılış saatinden sonra olmalıdır.");
            }
            if (ModelState.IsValid)
            {
                await klinikServisi.KlinikEkleAsync(klinik);
                TempData["msj"] = klinik.KlinikAdi + " kliniği veri tabanına eklendi";
                return RedirectToAction("Index");
            }
            TempData["msj"] = "Lütfen geçerli bir klinik bilgisi girin";
            return View("KlinikEkle", klinik);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> KlinikGuncelle(int id)
        {
            if (id < 1)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }
            var klinik = await klinikServisi.GetKlinikByIdAsync(id);
            if (klinik is null)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }
            return View(klinik);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikGuncelle(Klinik klinik)
        {
            if (await klinikServisi.GetKlinikByIdAsync(klinik.KlinikId) == null) return NotFound();

            if (klinik.AcilisSaati.HasValue && klinik.KapanisSaati.HasValue && klinik.AcilisSaati >= klinik.KapanisSaati)
            {
                ModelState.AddModelError("KapanisSaati", "Kapanış saati açılış saatinden sonra olmalıdır.");
            }
            if (ModelState.IsValid)
            {
                await klinikServisi.KlinikGuncelleAsync(klinik);
                TempData["msj"] = klinik.KlinikAdi + " kliniği güncellendi";
                return RedirectToAction("Index");
            }
            TempData["msj"] = "Lütfen geçerli bir klinik bilgisi girin";
            return View(klinik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> KlinikSil(int id)
        {
            if (id < 1)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }

            var sonuc = await klinikServisi.KlinikSilAsync(id);
            TempData["msj"] = sonuc.Mesaj;
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> KlinikDetay(int id)
        {
            if (id < 1)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }
            var klinik = await klinikServisi.GetKlinikDetayAsync(id);
            if (klinik is null)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }
            return View(klinik);
        }
    }
}
