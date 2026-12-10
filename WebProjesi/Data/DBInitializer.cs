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
                    KullaniciAd = "Sistem",
                    KullaniciSoyadi = "Yöneticisi",
                    EmailConfirmed = true
                };

                var sonuc = await userManager.CreateAsync(adminKullanici, "sau");
                if (sonuc.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminKullanici, "Admin");
                }
            }
        }
    }
}
