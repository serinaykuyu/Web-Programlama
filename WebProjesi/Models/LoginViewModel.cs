using System.ComponentModel.DataAnnotations;

namespace WebProjesi.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]    //ödev dosyasında kullanıcı adı maildi
        [Display(Name = "E-posta")]
        public string? Eposta { get; set; }

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string? Sifre { get; set; }

        [Display(Name = "Beni Hatırla")]        //cookies
        public bool BeniHatirla { get; set; }
    }
}
