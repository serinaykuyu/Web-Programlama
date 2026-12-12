using Microsoft.AspNetCore.Identity;
using WebProjesi.Models;

namespace WebProjesi.Data
{
    public class DBInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<Kullanici>>();

            string[] roller = ["Admin", "Veteriner", "Uye"];    //üyeler hayvan sahiplerini temsil ediyor
            foreach (var rol in roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                    await roleManager.CreateAsync(new IdentityRole(rol));
            }

            string adminEmail = "b241210030@sakarya.edu.tr";
            var adminKullanici = await userManager.FindByEmailAsync(adminEmail);

            if (adminKullanici is null)
            {
                adminKullanici = new Kullanici
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    KullaniciAdi = "Sistem",
                    KullaniciSoyadi = "Yöneticisi",
                    EmailConfirmed = true
                };

                var sonuc = await userManager.CreateAsync(adminKullanici, "sau");
                if (sonuc.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminKullanici, "Admin");
                }
            }

            string veterinerEmail = "veteriner@sakarya.edu.tr";
            if (await userManager.FindByEmailAsync(veterinerEmail) is null)
            {
                var veterinerKullanici = new Kullanici
                {
                    UserName = veterinerEmail,
                    Email = veterinerEmail,
                    KullaniciAdi = "",
                    KullaniciSoyadi = "",
                    EmailConfirmed = true
                };

                var sonuc = await userManager.CreateAsync(veterinerKullanici, "sau");
                if (sonuc.Succeeded)
                    await userManager.AddToRoleAsync(veterinerKullanici, "Veteriner");
            }

            string uyeEmail = "uye@sakarya.edu.tr";
            if (await userManager.FindByEmailAsync(uyeEmail) is null)
            {
                var uyeKullanici = new Kullanici
                {
                    UserName = uyeEmail,
                    Email = uyeEmail,
                    KullaniciAdi = "",
                    KullaniciSoyadi = "",
                    EmailConfirmed = true
                };

                var sonuc = await userManager.CreateAsync(uyeKullanici, "sau");
                if (sonuc.Succeeded)
                    await userManager.AddToRoleAsync(uyeKullanici, "Uye");
            }
        }
    }
}
