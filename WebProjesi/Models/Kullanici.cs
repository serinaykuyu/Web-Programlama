using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebProjesi.Models
{
    public class Kullanici : IdentityUser
    {
        [Required, MaxLength(50)]
        public string Ad { get; set; } = "";

        [Required, MaxLength(50)]
        public string Soyad { get; set; } = "";
    }
}
