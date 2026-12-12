using System.ComponentModel.DataAnnotations;

namespace WebProjesi.Models
{
    public class KayitViewModel     //formdaki verileri güvenli bir şekilde almak için oluşturuldu
    {
        [Required(ErrorMessage = "Kullanıcı adı girmek zorunludur.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3 ile 20 karakter arasında olmalıdır.")]
        [Display(Name = "Kullanıcı Adı")]
        public string? KullaniciAdi { get; set; }       //required olmasına rağmen formlar en başında boş olduğundan nullable olabilirler

        [Required(ErrorMessage = "Kullanıcı soyadı girmek zorunludur.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Kullanıcı soyadı 3 ile 20 karakter arasında olmalıdır.")]
        [Display(Name = "Kullanıcı Soyadı")]
        public string? KullaniciSoyadi { get; set; }
        
        [Required(ErrorMessage = "Email girmek zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi girmelisiniz.")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Şifre girmek zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Şifre en az 3 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string? Sifre { get; set; }

        [Required(ErrorMessage = "Hesap türü girmek zorunludur.")]
        [Display(Name = "Hesap Türü")]
        public string? Rol { get; set; } = "Uye";  //kayıt olan kullanıcılar için default rol
    }
}
