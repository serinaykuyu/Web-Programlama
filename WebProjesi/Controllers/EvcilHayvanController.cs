using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Controllers
{
    [Authorize(Roles = "Uye,Admin,Veteriner")]
    public class EvcilHayvanController : Controller
    {
        private readonly IEvcilHayvanServisi _evcilHayvanServisi;
        private readonly UserManager<Kullanici> _userManager;

        public EvcilHayvanController(IEvcilHayvanServisi evcilHayvanServisi, UserManager<Kullanici> userManager)
        {
            _evcilHayvanServisi = evcilHayvanServisi;
            _userManager = userManager;
        }

        private string? AktifKullaniciId() => _userManager.GetUserId(User);

        private bool ErisimIzniVarMi(EvcilHayvan hayvan)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Veteriner"))
                return true;

            return hayvan.SahipId == AktifKullaniciId();
        }

        public async Task<IActionResult> Index()
        {
            // Üye yalnızca kendi hayvanlarını görür; Admin ve Veteriner tüm kayıtları görebilir
            string? sahipFiltresi = (User.IsInRole("Admin") || User.IsInRole("Veteriner"))
                ? null
                : AktifKullaniciId();

            var hayvanlar = await _evcilHayvanServisi.HayvanlariGetirAsync(sahipFiltresi);
            return View(hayvanlar);
        }

        public async Task<IActionResult> EvcilHayvanDetay(int id)
        {
            var hayvan = await _evcilHayvanServisi.HayvanGetirByIdAsync(id);
            if (hayvan == null)
            {
                return NotFound();
            }

            if (!ErisimIzniVarMi(hayvan))
            {
                return Forbid();
            }

            return View(hayvan);
        }

        [HttpGet]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> EvcilHayvanEkle()
        {
            if (User.IsInRole("Admin"))
            {
                await SahipleriDoldurAsync();
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> EvcilHayvanEkle(EvcilHayvan hayvan, double? kiloDegeri, string? kiloBirimi)
        {
            ModelState.Remove("Sahip");
            ModelState.Remove("SahipId");
            KiloAyarla(hayvan, kiloDegeri, kiloBirimi);

            if (User.IsInRole("Admin"))
            {
                if (string.IsNullOrWhiteSpace(hayvan.SahipId) || await _userManager.FindByIdAsync(hayvan.SahipId) == null)
                {
                    ModelState.AddModelError("SahipId", "Lütfen bir hayvan sahibi seçiniz.");
                }
            }
            else
            {
                hayvan.SahipId = AktifKullaniciId()!;
            }

            if (ModelState.IsValid)
            {
                var sonuc = await _evcilHayvanServisi.HayvanEkleAsync(hayvan);
                if (sonuc.Basarili)
                {
                    TempData["msj"] = sonuc.Mesaj;
                    return RedirectToAction("EvcilHayvanDetay", new { id = hayvan.HayvanId });
                }
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            }

            if (User.IsInRole("Admin"))
            {
                await SahipleriDoldurAsync();
            }
            return View(hayvan);
        }

        [HttpGet]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> EvcilHayvanGuncelle(int id)
        {
            var hayvan = await _evcilHayvanServisi.HayvanGetirByIdAsync(id);
            if (hayvan == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && hayvan.SahipId != AktifKullaniciId())
            {
                return Forbid();
            }

            return View(hayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> EvcilHayvanGuncelle(EvcilHayvan hayvan, double? kiloDegeri, string? kiloBirimi)
        {
            var mevcut = await _evcilHayvanServisi.HayvanGetirByIdAsync(hayvan.HayvanId);
            if (mevcut == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && mevcut.SahipId != AktifKullaniciId())
            {
                return Forbid();
            }

            ModelState.Remove("Sahip");
            ModelState.Remove("SahipId");
            KiloAyarla(hayvan, kiloDegeri, kiloBirimi);

            if (ModelState.IsValid)
            {
                var sonuc = await _evcilHayvanServisi.HayvanGuncelleAsync(hayvan);
                if (sonuc.Basarili)
                {
                    TempData["msj"] = sonuc.Mesaj;
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            }

            return View(hayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> EvcilHayvanSil(int id)
        {
            var hayvan = await _evcilHayvanServisi.HayvanGetirByIdAsync(id);
            if (hayvan == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && hayvan.SahipId != AktifKullaniciId())
            {
                return Forbid();
            }

            var sonuc = await _evcilHayvanServisi.HayvanSilAsync(id);
            TempData["msj"] = sonuc.Mesaj;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiEkle(AsiKaydi asiKaydi)
        {
            var hayvan = await _evcilHayvanServisi.HayvanGetirByIdAsync(asiKaydi.EvcilHayvanId);
            if (hayvan == null)
            {
                return NotFound();
            }

            if (!ErisimIzniVarMi(hayvan))
            {
                return Forbid();
            }

            ModelState.Remove("EvcilHayvan");

            if (!ModelState.IsValid)
            {
                TempData["msj"] = "Lütfen aşı adı ve tarih bilgilerini geçerli şekilde girin.";
                return RedirectToAction("EvcilHayvanDetay", new { id = asiKaydi.EvcilHayvanId });
            }

            var sonuc = await _evcilHayvanServisi.AsiEkleAsync(asiKaydi);
            TempData["msj"] = sonuc.Mesaj;
            return RedirectToAction("EvcilHayvanDetay", new { id = asiKaydi.EvcilHayvanId });
        }

        [HttpGet]
        public async Task<IActionResult> AsiGuncelle(int id)
        {
            var asi = await _evcilHayvanServisi.AsiGetirByIdAsync(id);
            if (asi == null)
            {
                return NotFound();
            }

            if (asi.EvcilHayvan == null || !ErisimIzniVarMi(asi.EvcilHayvan))
            {
                return Forbid();
            }

            return View(asi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiGuncelle(AsiKaydi asiKaydi)
        {
            var mevcut = await _evcilHayvanServisi.AsiGetirByIdAsync(asiKaydi.AsiKaydiId);
            if (mevcut == null)
            {
                return NotFound();
            }

            if (mevcut.EvcilHayvan == null || !ErisimIzniVarMi(mevcut.EvcilHayvan))
            {
                return Forbid();
            }

            ModelState.Remove("EvcilHayvan");

            if (ModelState.IsValid)
            {
                var sonuc = await _evcilHayvanServisi.AsiGuncelleAsync(asiKaydi);
                if (sonuc.Basarili)
                {
                    TempData["msj"] = sonuc.Mesaj;
                    return RedirectToAction("EvcilHayvanDetay", new { id = sonuc.HayvanId });
                }
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            }

            asiKaydi.EvcilHayvan = mevcut.EvcilHayvan;
            return View(asiKaydi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiSil(int id)
        {
            var asi = await _evcilHayvanServisi.AsiGetirByIdAsync(id);
            if (asi == null)
            {
                return NotFound();
            }

            if (asi.EvcilHayvan == null || !ErisimIzniVarMi(asi.EvcilHayvan))
            {
                return Forbid();
            }

            var sonuc = await _evcilHayvanServisi.AsiSilAsync(id);
            TempData["msj"] = sonuc.Mesaj;
            return RedirectToAction("EvcilHayvanDetay", new { id = sonuc.HayvanId });
        }

        private async Task SahipleriDoldurAsync()
        {
            var uyeler = await _userManager.GetUsersInRoleAsync("Uye");
            var liste = uyeler.Select(u => new
            {
                Id = u.Id,
                GorunenAd = string.IsNullOrWhiteSpace(u.KullaniciAdi)
                    ? u.Email
                    : $"{u.KullaniciAdi} {u.KullaniciSoyadi} ({u.Email})"
            }).ToList();

            ViewBag.Sahipler = new SelectList(liste, "Id", "GorunenAd");
        }

        private void KiloAyarla(EvcilHayvan hayvan, double? kiloDegeri, string? kiloBirimi)
        {
            ModelState.Remove("Kilo");

            string birim = string.Equals(kiloBirimi, "g", StringComparison.OrdinalIgnoreCase) ? "g" : "kg";
            ViewBag.KiloBirimi = birim;
            ViewBag.KiloDegeri = kiloDegeri;

            if (!kiloDegeri.HasValue || double.IsNaN(kiloDegeri.Value) || double.IsInfinity(kiloDegeri.Value))
            {
                ModelState.AddModelError("Kilo", "Ağırlık bilgisi zorunludur.");
                return;
            }

            bool gramMi = birim == "g";
            double kg = gramMi ? kiloDegeri.Value / 1000.0 : kiloDegeri.Value;

            if (kg < 0.001 || kg > 500)
            {
                ModelState.AddModelError("Kilo", gramMi
                    ? "Geçerli bir ağırlık giriniz (1 g – 500000 g)."
                    : "Geçerli bir ağırlık giriniz (0.001 kg – 500 kg).");
                return;
            }

            hayvan.Kilo = Math.Round(kg, 3); // 1 gram hassasiyeti
        }
    }
}
