using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Controllers
{
    [Authorize(Roles = "Uye,Admin,Veteriner")]
    public class RandevuController : Controller
    {
        private readonly IRandevuServisi _randevuServisi;
        private readonly IEvcilHayvanServisi _evcilHayvanServisi;
        private readonly IHizmetServisi _hizmetServisi;
        private readonly IVeterinerServisi _veterinerServisi;
        private readonly UserManager<Kullanici> _userManager;

        public RandevuController(IRandevuServisi randevuServisi, IEvcilHayvanServisi evcilHayvanServisi, IHizmetServisi hizmetServisi, IVeterinerServisi veterinerServisi, UserManager<Kullanici> userManager)
        {
            _randevuServisi = randevuServisi;
            _evcilHayvanServisi = evcilHayvanServisi;
            _hizmetServisi = hizmetServisi;
            _veterinerServisi = veterinerServisi;
            _userManager = userManager;
        }

        private string? AktifKullaniciId() => _userManager.GetUserId(User);

        public async Task<IActionResult> Index(RandevuDurumu? durum = null)
        {
            string? sahipFiltresi = null;
            string? vetKullaniciFiltresi = null;
            var aktifId = AktifKullaniciId();

            if (User.IsInRole("Veteriner") && !User.IsInRole("Admin"))
            {
                vetKullaniciFiltresi = aktifId;
                ViewBag.VeterinerProfiliBagli = !string.IsNullOrEmpty(aktifId) && await _randevuServisi.VeterinerProfiliVarMiAsync(aktifId);
            }
            else if (User.IsInRole("Uye") && !User.IsInRole("Admin"))
            {
                sahipFiltresi = aktifId;
            }

            ViewBag.SeciliDurum = durum;
            var randevular = await _randevuServisi.RandevulariGetirAsync(sahipFiltresi, vetKullaniciFiltresi, durum);
            return View(randevular);
        }

        private bool GoruntulemeIzniVarMi(Randevu randevu)
        {
            if (User.IsInRole("Admin"))
                return true;

            var aktifId = AktifKullaniciId();
            if (User.IsInRole("Veteriner"))
                return randevu.Veteriner?.KullaniciId == aktifId;

            return randevu.EvcilHayvan?.SahipId == aktifId;
        }

        public async Task<IActionResult> RandevuDetay(int id)
        {
            var randevu = await _randevuServisi.RandevuGetirByIdAsync(id);
            if (randevu == null)
            {
                return NotFound();
            }

            if (!GoruntulemeIzniVarMi(randevu))
            {
                return Forbid();
            }

            return View(randevu);
        }

        [HttpGet]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> RandevuAl()
        {
            await FormVerileriniDoldurAsync();
            return View(new Randevu());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> RandevuAl(Randevu randevu, string? tarih, string? saat)
        {
            ModelState.Remove("EvcilHayvan");
            ModelState.Remove("Veteriner");
            ModelState.Remove("Hizmet");
            ModelState.Remove("RandevuTarihi");

            bool tarihGecerli = DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenTarih);
            bool saatGecerli = TimeOnly.TryParseExact(saat, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenSaat);

            if (!tarihGecerli || !saatGecerli)
            {
                ModelState.AddModelError(string.Empty, "Lütfen geçerli bir randevu tarihi ve uygun saat seçiniz.");
            }
            else
            {
                randevu.RandevuTarihi = secilenTarih.ToDateTime(secilenSaat);
            }

            if (ModelState.IsValid)
            {
                string? aktifSahipId = User.IsInRole("Admin") ? null : AktifKullaniciId();
                var sonuc = await _randevuServisi.RandevuOlusturAsync(randevu, aktifSahipId);

                if (sonuc.Basarili)
                {
                    TempData["msj"] = sonuc.Mesaj;
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            }

            ViewBag.SeciliTarih = tarih;
            ViewBag.SeciliSaat = saat;
            await FormVerileriniDoldurAsync();
            return View(randevu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> DurumGuncelle(int randevuId, RandevuDurumu yeniDurum)
        {
            var randevu = await _randevuServisi.RandevuGetirByIdAsync(randevuId);
            if (randevu == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && randevu.Veteriner?.KullaniciId != AktifKullaniciId())
            {
                return Forbid();
            }

            var sonuc = await _randevuServisi.DurumGuncelleAsync(randevuId, yeniDurum);
            TempData["msj"] = sonuc.Mesaj;
            return RedirectToAction("RandevuDetay", new { id = randevuId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RandevuIptalEt(int randevuId)
        {
            var randevu = await _randevuServisi.RandevuGetirByIdAsync(randevuId);
            if (randevu == null)
            {
                return NotFound();
            }

            if (!GoruntulemeIzniVarMi(randevu))
            {
                return Forbid();
            }

            var sonuc = await _randevuServisi.DurumGuncelleAsync(randevuId, RandevuDurumu.IptalEdildi);
            TempData["msj"] = sonuc.Mesaj;
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> MuayeneNotuKaydet(int randevuId, string? muayeneNotu, bool tamamla = false)
        {
            var randevu = await _randevuServisi.RandevuGetirByIdAsync(randevuId);
            if (randevu == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && randevu.Veteriner?.KullaniciId != AktifKullaniciId())
            {
                return Forbid();
            }

            var sonuc = await _randevuServisi.MuayeneNotuKaydetAsync(randevuId, muayeneNotu, tamamla);
            TempData["msj"] = sonuc.Mesaj;
            return RedirectToAction("RandevuDetay", new { id = randevuId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RandevuSil(int id)
        {
            var sonuc = await _randevuServisi.RandevuSilAsync(id);
            TempData["msj"] = sonuc.Mesaj;
            return RedirectToAction("Index");
        }

        private async Task FormVerileriniDoldurAsync()
        {
            string? sahipFiltresi = User.IsInRole("Admin") ? null : AktifKullaniciId();
            var hayvanlar = await _evcilHayvanServisi.HayvanlariGetirAsync(sahipFiltresi);

            var hayvanListesi = hayvanlar.Select(h => new
            {
                Id = h.HayvanId,
                GorunenAd = User.IsInRole("Admin")
                    ? $"{h.Ad} ({h.Tur}) - {h.Sahip?.Email}"
                    : $"{h.Ad} ({h.Tur} / {h.Irk})"
            }).ToList();

            ViewBag.HayvanSayisi = hayvanListesi.Count;
            ViewBag.EvcilHayvanlar = new SelectList(hayvanListesi, "Id", "GorunenAd");
            ViewBag.Hizmetler = await _hizmetServisi.GetHizmetlerAsync();
        }
    }
}
