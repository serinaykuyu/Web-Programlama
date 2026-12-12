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

        public IActionResult KayitOl()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> KayitOl(KayitViewModel kayitBilgisi)
        {
            if(!ModelState.IsValid)
            {
                TempData["msj"] = "Lütfen geçerli kayıt bilgileri girin";
                return View(kayitBilgisi);
            }
            if(kayitBilgisi.Rol != "Veteriner" && kayitBilgisi.Rol != "Uye")
            {
                TempData["msj"] = "Lütfen geçerli bir rol seçin";
                return View(kayitBilgisi);
            }
            
            var yeniKullanici = new Kullanici
            {
                UserName = kayitBilgisi.Email,              //identity girişinde UserName alanı Email olarak kullanılır
                KullaniciAdi = kayitBilgisi.KullaniciAdi,
                KullaniciSoyadi = kayitBilgisi.KullaniciSoyadi,
                Email = kayitBilgisi.Email 
            };

            var sonuc = await kullaniciYoneticisi.CreateAsync(yeniKullanici, kayitBilgisi.Sifre);
            if (sonuc.Succeeded)
            {
                await kullaniciYoneticisi.AddToRoleAsync(yeniKullanici, kayitBilgisi.Rol);   //rol kullanıcıya atandı
                await girisYoneticisi.SignInAsync(yeniKullanici, false);
                TempData["msj"] = yeniKullanici.KullaniciAdi + " " + yeniKullanici.KullaniciSoyadi + " sisteme kaydedildi";
                return RedirectToAction("Index", "Home");
            }
            if (sonuc.Errors.Any(e => e.Code == "DuplicateUserName" || e.Code == "DuplicateEmail"))  //listedeki her e hatası için o hatanın hata koduna bakar ve eğer email, username hatası varsa çalışır
            {
                TempData["msj"] = "Bu e-posta adresi veya kullanıcı adı zaten kullanılıyor";
                return View(kayitBilgisi);
            }
            else
            {
                TempData["msj"] = "Kayıt işlemi başarısız oldu, bilgilerinizi kontrol edin";
            }
            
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
    }
}
