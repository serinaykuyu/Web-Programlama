using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Controllers
{
    public class VeterinerController : Controller
    {
        private readonly IVeterinerServisi _veterinerServisi;
        private readonly IKlinikServisi _klinikServisi;
        private readonly IHizmetServisi _hizmetServisi;
        private readonly UserManager<Kullanici> _userManager;

        public VeterinerController(IVeterinerServisi veterinerServisi, IKlinikServisi klinikServisi, IHizmetServisi hizmetServisi, UserManager<Kullanici> userManager)
        {
            _veterinerServisi = veterinerServisi;
            _klinikServisi = klinikServisi;
            _hizmetServisi = hizmetServisi;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var veterinerler = await _veterinerServisi.VeterinerleriGetirAsync();
            return View(veterinerler);
        }

        public async Task<IActionResult> VeterinerDetay(int id)
        {
            var veteriner = await _veterinerServisi.VeterinerGetirByIdAsync(id);
            if (veteriner == null)
            {
                return NotFound();
            }
            return View(veteriner);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> VeterinerEkle()
        {
            await FormVerileriniDoldurAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> VeterinerEkle(Veteriner veteriner, List<int> seciliHizmetler)
        {
            ModelState.Remove("Klinik");
            ModelState.Remove("Kullanici");

            if (await _klinikServisi.GetKlinikByIdAsync(veteriner.KlinikId) == null)
            {
                ModelState.AddModelError("KlinikId", "Lütfen geçerli bir klinik seçiniz.");
            }

            if (string.IsNullOrWhiteSpace(veteriner.KullaniciId))
            {
                veteriner.KullaniciId = null;
            }
            else
            {
                var hesap = await _userManager.FindByIdAsync(veteriner.KullaniciId);
                if (hesap == null || !await _userManager.IsInRoleAsync(hesap, "Veteriner"))
                {
                    ModelState.AddModelError("KullaniciId", "Geçerli bir veteriner kullanıcı hesabı seçiniz.");
                }
                else if ((await _veterinerServisi.VeterinerleriGetirAsync()).Any(v => v.KullaniciId == veteriner.KullaniciId))
                {
                    ModelState.AddModelError("KullaniciId", "Bu kullanıcı hesabı zaten başka bir veteriner profiline bağlı.");
                }
            }

            if (ModelState.IsValid)
            {
                await _veterinerServisi.VeterinerEkleAsync(veteriner, seciliHizmetler);
                TempData["msj"] = $"{veteriner.AdSoyad} veteriner hekim olarak eklendi.";
                return RedirectToAction("VeterinerDetay", new { id = veteriner.VeterinerId });
            }

            await FormVerileriniDoldurAsync(seciliHizmetler);
            return View(veteriner);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> VeterinerGuncelle(int id)
        {
            var veteriner = await _veterinerServisi.VeterinerGetirByIdAsync(id);
            if (veteriner == null)
            {
                return NotFound();
            }

            var seciliHizmetler = veteriner.VeterinerHizmetler.Select(vh => vh.HizmetId).ToList();
            await FormVerileriniDoldurAsync(seciliHizmetler);
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> VeterinerGuncelle(Veteriner veteriner, List<int> seciliHizmetler)
        {
            if (await _veterinerServisi.VeterinerGetirByIdAsync(veteriner.VeterinerId) == null)
            {
                return NotFound();
            }

            ModelState.Remove("Klinik");
            ModelState.Remove("Kullanici");

            if (await _klinikServisi.GetKlinikByIdAsync(veteriner.KlinikId) == null)
            {
                ModelState.AddModelError("KlinikId", "Lütfen geçerli bir klinik seçiniz.");
            }

            if (string.IsNullOrWhiteSpace(veteriner.KullaniciId))
            {
                veteriner.KullaniciId = null;
            }
            else
            {
                var hesap = await _userManager.FindByIdAsync(veteriner.KullaniciId);
                if (hesap == null || !await _userManager.IsInRoleAsync(hesap, "Veteriner"))
                {
                    ModelState.AddModelError("KullaniciId", "Geçerli bir veteriner kullanıcı hesabı seçiniz.");
                }
                else if ((await _veterinerServisi.VeterinerleriGetirAsync()).Any(v => v.KullaniciId == veteriner.KullaniciId && v.VeterinerId != veteriner.VeterinerId))
                {
                    ModelState.AddModelError("KullaniciId", "Bu kullanıcı hesabı zaten başka bir veteriner profiline bağlı.");
                }
            }

            if (ModelState.IsValid)
            {
                await _veterinerServisi.VeterinerGuncelleAsync(veteriner, seciliHizmetler);
                TempData["msj"] = $"{veteriner.AdSoyad} bilgileri güncellendi.";
                return RedirectToAction("Index");
            }

            await FormVerileriniDoldurAsync(seciliHizmetler);
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> VeterinerSil(int id)
        {
            var sonuc = await _veterinerServisi.VeterinerSilAsync(id);
            TempData["msj"] = sonuc.hataMesaji;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MusaitZamanEkle(VeterinerMusaitMi musaitZaman)
        {
            ModelState.Remove("Veteriner");

            if (!ModelState.IsValid)
            {
                TempData["msj"] = "Lütfen gün, başlangıç ve bitiş saatlerini eksiksiz girin.";
                return RedirectToAction("VeterinerDetay", new { id = musaitZaman.VeterinerId });
            }

            var sonuc = await _veterinerServisi.MusaitZamaniEkleAsync(musaitZaman);
            TempData["msj"] = sonuc.hataMesaji;
            return RedirectToAction("VeterinerDetay", new { id = musaitZaman.VeterinerId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MusaitZamanSil(int id)
        {
            var sonuc = await _veterinerServisi.MusaitZamaniSilAsync(id);
            TempData["msj"] = sonuc.hataMesaji;
            if (sonuc.VeterinerId > 0)
            {
                return RedirectToAction("VeterinerDetay", new { id = sonuc.VeterinerId });
            }
            return RedirectToAction("Index");
        }

        private async Task FormVerileriniDoldurAsync(List<int>? seciliHizmetler = null)
        {
            var klinikler = await _klinikServisi.GetKliniklerAsync();
            ViewBag.Klinikler = new SelectList(klinikler, "KlinikId", "KlinikAdi");

            var veterinerKullanicilar = await _userManager.GetUsersInRoleAsync("Veteriner");
            var hesapListesi = veterinerKullanicilar.Select(u =>
            {
                var adSoyad = $"{u.KullaniciAdi} {u.KullaniciSoyadi}".Trim();
                return new
                {
                    Id = u.Id,
                    AdSoyad = adSoyad,
                    GorunenAd = string.IsNullOrWhiteSpace(adSoyad)
                        ? u.Email ?? ""
                        : $"{adSoyad} ({u.Email})"
                };
            }).ToList();

            ViewBag.VeterinerHesaplari = new SelectList(hesapListesi, "Id", "GorunenAd");
            ViewBag.HesapAdSoyadMap = hesapListesi.ToDictionary(h => h.Id, h => h.AdSoyad);

            ViewBag.TumHizmetler = await _hizmetServisi.GetHizmetlerAsync();
            ViewBag.SeciliHizmetIdler = seciliHizmetler ?? new List<int>();
        }
    }
}