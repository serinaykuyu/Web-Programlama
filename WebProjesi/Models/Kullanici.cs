using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebProjesi.Models
{
    public class Kullanici : IdentityUser
    {
        [StringLength(64)]
        public string? McpApiKey { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı girmek zorunludur.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3 ile 20 karakter arasında olmalıdır.")]
        [Display(Name = "Kullanıcı Adı")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kullanıcı soyadı girmek zorunludur.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Kullanıcı soyadı 3 ile 20 karakter arasında olmalıdır.")]
        [Display(Name = "Kullanıcı Soyadı")]
        public string KullaniciSoyadi { get; set; } = string.Empty;

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}
