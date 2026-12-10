using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebProjesi.Models
{
    public class AsiKaydi   //aşı
    {
        [Key]
        public int AsiKaydiId { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yapıldığı tarih zorunludur.")]
        [Display(Name = "Yapıldığı Tarih")]
        public DateTime AsiTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Bir Sonraki Doz Tarihi")]
        public DateTime? SonrakiAsiTarihi { get; set; }

        [Required]
        [Display(Name = "Evcil Hayvan")]
        public int EvcilHayvanId { get; set; }

        [ForeignKey("EvcilHayvanId")]
        public EvcilHayvan? EvcilHayvan { get; set; }
    }
}
