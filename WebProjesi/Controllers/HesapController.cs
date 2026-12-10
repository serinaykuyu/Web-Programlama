using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebProjesi.Models;

namespace WebProjesi.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<Kullanici> kullaniciYoneticisi;
        private readonly SignInManager<Kullanici> girisYoneticisi;

        public HesapController(UserManager<Kullanici> kullaniciYoneticisi, SignInManager<Kullanici> girisYoneticisi)
        {
            this.kullaniciYoneticisi = kullaniciYoneticisi;
            this.girisYoneticisi = girisYoneticisi;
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
                TempData["msj"] = "Sisteme giriş yapıldı";
                return RedirectToAction("Index", "Home");
            }

            TempData["msj"] = "E-posta veya şifre hatalı";
            return View(girisBilgisi);
        }

        public IActionResult KayitOl()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> KayitOl(Kullanici kullanici, string sifre)
        {
            if (kullanici is null || string.IsNullOrEmpty(sifre))
            {
                TempData["msj"] = "Lütfen tüm alanları doldurun";
                return RedirectToAction("KayitOl");
            }

            kullanici.UserName = kullanici.Email; // Identity girişinde UserName alanı Email olarak kullanılır
            var sonuc = await kullaniciYoneticisi.CreateAsync(kullanici, sifre);
            if (sonuc.Succeeded)
            {
                await girisYoneticisi.SignInAsync(kullanici, false);
                TempData["msj"] = kullanici.KullaniciAd + " " + kullanici.KullaniciSoyadi + " sisteme kaydedildi";
                return RedirectToAction("Index", "Home");
            }

            TempData["msj"] = "Kayıt işlemi başarısız oldu, bilgilerinizi kontrol edin";
            return View(kullanici);
        }

        public async Task<IActionResult> CikisYap()
        {
            await girisYoneticisi.SignOutAsync();
            TempData["msj"] = "Oturum kapatıldı";
            return RedirectToAction("Index", "Home");
        }
    }
}
