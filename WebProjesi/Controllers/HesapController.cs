using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using WebProjesi.Data;
using WebProjesi.Models;
using Microsoft.AspNetCore.Authorization;

namespace WebProjesi.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<Kullanici> kullaniciYoneticisi;
        private readonly SignInManager<Kullanici> girisYoneticisi;
        private readonly DBContext _context;

        public HesapController(UserManager<Kullanici> kullaniciYoneticisi, SignInManager<Kullanici> girisYoneticisi, DBContext context)
        {
            this.kullaniciYoneticisi = kullaniciYoneticisi;
            this.girisYoneticisi = girisYoneticisi;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel girisBilgisi)
        {
            if (!ModelState.IsValid)
            {
                TempData["msj"] = "Lütfen geçerli giriş bilgileri girin";
                return View(girisBilgisi);
            }

            // Email ve şifre ile giriş kontrolü yapılır
            var sonuc = await girisYoneticisi.PasswordSignInAsync(girisBilgisi.Email, girisBilgisi.Sifre, girisBilgisi.BeniHatirla, false);
            if (sonuc.Succeeded)
            {
                var kullanici = await kullaniciYoneticisi.FindByEmailAsync(girisBilgisi.Email);
                var roller = await kullaniciYoneticisi.GetRolesAsync(kullanici!);
                var rolAdi = roller.FirstOrDefault() ?? "Kullanıcı";

                TempData["msj"] = rolAdi + " olarak sisteme giriş yapıldı";
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı");
            TempData["msj"] = "E-posta veya şifre hatalı";
            return View(girisBilgisi);
        }

        [HttpGet]
        public async Task<IActionResult> KayitOl()
        {
            await KlinikleriDoldurAsync();
            return View();
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> KayitOl(KayitViewModel kayitBilgisi, string? uzmanlikAlani, int? klinikId)
        {
            ViewBag.UzmanlikAlani = uzmanlikAlani;

            if (kayitBilgisi.Rol != "Veteriner" && kayitBilgisi.Rol != "Uye")
            {
                ModelState.AddModelError("Rol", "Lütfen geçerli bir rol seçin");
            }

            bool veterinerMi = kayitBilgisi.Rol == "Veteriner";
            if (veterinerMi)
            {
                if (string.IsNullOrWhiteSpace(uzmanlikAlani))
                {
                    ModelState.AddModelError("UzmanlikAlani", "Veteriner hesabı için uzmanlık alanı zorunludur.");
                }
                else if (uzmanlikAlani.Trim().Length > 150)
                {
                    ModelState.AddModelError("UzmanlikAlani", "Uzmanlık alanı en fazla 150 karakter olabilir.");
                }

                if (!klinikId.HasValue || !await _context.Klinikler.AnyAsync(k => k.KlinikId == klinikId.Value))
                {
                    ModelState.AddModelError("KlinikId", "Veteriner hesabı için geçerli bir klinik seçmelisiniz.");
                }
            }

            if (!ModelState.IsValid)
            {
                TempData["msj"] = "Lütfen geçerli kayıt bilgileri girin";
                await KlinikleriDoldurAsync(klinikId);
                return View(kayitBilgisi);
            }

            var yeniKullanici = new Kullanici
            {
                UserName = kayitBilgisi.Email,
                KullaniciAdi = kayitBilgisi.KullaniciAdi!,
                KullaniciSoyadi = kayitBilgisi.KullaniciSoyadi!,
                Email = kayitBilgisi.Email,
                McpApiKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(24))
            };

            var sonuc = await kullaniciYoneticisi.CreateAsync(yeniKullanici, kayitBilgisi.Sifre!);
            if (sonuc.Succeeded)
            {
                await kullaniciYoneticisi.AddToRoleAsync(yeniKullanici, kayitBilgisi.Rol!);

                if (veterinerMi)
                {
                    var adSoyad = $"{yeniKullanici.KullaniciAdi} {yeniKullanici.KullaniciSoyadi}".Trim();
                    _context.Veterinerler.Add(new Veteriner
                    {
                        AdSoyad = string.IsNullOrWhiteSpace(adSoyad) ? yeniKullanici.Email! : adSoyad,
                        UzmanlikAlani = uzmanlikAlani!.Trim(),
                        KlinikId = klinikId!.Value,
                        KullaniciId = yeniKullanici.Id
                    });
                    await _context.SaveChangesAsync();
                }

                await girisYoneticisi.SignInAsync(yeniKullanici, false);
                TempData["msj"] = yeniKullanici.KullaniciAdi + " " + yeniKullanici.KullaniciSoyadi + " sisteme kaydedildi";
                return RedirectToAction("Index", "Home");
            }

            if (sonuc.Errors.Any(e => e.Code == "DuplicateUserName" || e.Code == "DuplicateEmail"))
            {
                ModelState.AddModelError(string.Empty, "Bu e-posta adresi veya kullanıcı adı zaten kullanılıyor.");
                TempData["msj"] = "Bu e-posta adresi veya kullanıcı adı zaten kullanılıyor";
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Kayıt işlemi başarısız oldu, bilgilerinizi kontrol edin.");
                TempData["msj"] = "Kayıt işlemi başarısız oldu, bilgilerinizi kontrol edin";
            }

            await KlinikleriDoldurAsync(klinikId);
            return View(kayitBilgisi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]      //başka siteler cookiesleri kullanarak bilgileri çalmasın diyeymiş
        public async Task<IActionResult> CikisYap()
        {
            await girisYoneticisi.SignOutAsync();
            TempData["msj"] = "Oturum kapatıldı";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task KlinikleriDoldurAsync(int? seciliKlinikId = null)
        {
            var klinikler = await _context.Klinikler.OrderBy(k => k.KlinikAdi).ToListAsync();
            ViewBag.KlinikVarMi = klinikler.Any();
            ViewBag.Klinikler = new SelectList(klinikler, "KlinikId", "KlinikAdi", seciliKlinikId);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> McpErisim()
        {
            var kullanici = await kullaniciYoneticisi.GetUserAsync(User);
            if (kullanici == null) return RedirectToAction("Login");

            if (string.IsNullOrEmpty(kullanici.McpApiKey))
            {
                kullanici.McpApiKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
                await kullaniciYoneticisi.UpdateAsync(kullanici);
            }

            ViewBag.McpEndpoint = $"{Request.Scheme}://{Request.Host}/mcp";
            return View(kullanici);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> McpAnahtarYenile()
        {
            var kullanici = await kullaniciYoneticisi.GetUserAsync(User);
            if (kullanici == null) return RedirectToAction("Login");

            kullanici.McpApiKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
            await kullaniciYoneticisi.UpdateAsync(kullanici);

            TempData["msj"] = "MCP erişim anahtarınız yenilendi. Eski anahtar artık geçersizdir.";
            return RedirectToAction(nameof(McpErisim));
        }
    }
}
