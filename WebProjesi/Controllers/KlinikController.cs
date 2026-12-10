using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebProjesi.Data;
using WebProjesi.Models;

namespace WebProjesi.Controllers
{
    public class KlinikController : Controller
    {
        private readonly DBContext k;

        public KlinikController(DBContext context)
        {
            k = context;
        }

        public IActionResult Index()
        {
            var klinikler = k.Klinikler.ToList();
            return View(klinikler);
        }

        public IActionResult KlinikEkle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult KlinikKaydet(Klinik klinik)
        {
            if (ModelState.IsValid)
            {
                k.Klinikler.Add(klinik);
                k.SaveChanges();
                TempData["msj"] = klinik.KlinikAdi + " kliniği veri tabanına eklendi";
                return RedirectToAction("Index");
            }
            TempData["msj"] = "Lütfen geçerli bir klinik bilgisi girin";
            return RedirectToAction("KlinikEkle");
        }

        public IActionResult KlinikSil(int id)
        {
            if (id < 1)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }

            var klinik = k.Klinikler.FirstOrDefault(x => x.KlinikId == id);
            if (klinik is null)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }

            var veterinerSayisi = k.Veterinerler.Where(x => x.KlinikId == id).Count();
            if (veterinerSayisi > 0)
            {
                TempData["msj"] = klinik.KlinikAdi + " adlı kliniğe bağlı " + veterinerSayisi + " adet veteriner var. Önce veterinerleri silin";
                return RedirectToAction("Index");
            }

            var hizmetSayisi = k.Hizmetler.Where(x => x.KlinikId == id).Count();
            if (hizmetSayisi > 0)
            {
                TempData["msj"] = klinik.KlinikAdi + " adlı kliniğe bağlı " + hizmetSayisi + " adet hizmet var. Önce hizmetleri silin";
                return RedirectToAction("Index");
            }

            k.Klinikler.Remove(klinik);
            k.SaveChanges();
            TempData["msj"] = klinik.KlinikAdi + " adlı klinik silindi";
            return RedirectToAction("Index");
        }

        public IActionResult KlinikDetay(int id)
        {
            if (id < 1)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }

            var klinik = k.Klinikler
                .Include(x => x.Veterinerler)
                .Include(x => x.Hizmetler)
                .FirstOrDefault(x => x.KlinikId == id);

            if (klinik is null)
            {
                TempData["msj"] = "Lütfen geçerli bir klinik seçin";
                return RedirectToAction("Index");
            }

            return View(klinik);
        }
    }
}
