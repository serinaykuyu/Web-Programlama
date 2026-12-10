using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebProjesi.Models
{
    public class Kullanici : IdentityUser
    {
        [Required(ErrorMessage = "İsim girmek zorunludur.")]
        [StringLength(100)]
        [Display(Name = "İsim")]
        public string KullaniciAd { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyisim girmek zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Soyisim")]
        public string KullaniciSoyadi { get; set; } = string.Empty;

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}
