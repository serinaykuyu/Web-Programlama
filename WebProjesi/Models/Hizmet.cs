using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebProjesi.Models
{
    public class Hizmet
    {
        [Key]
        public int HizmetId { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Hizmet Adı")]
        public string HizmetAdi { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Range(1, 1440, ErrorMessage = "Hizmet süresi 1 ile 1440 dakika arasında olmalıdır.")]
        [Required(ErrorMessage = "Hizmet süresi zorunludur.")]
        [Display(Name = "Hizmet Süresi")]
        public int HizmetSuresi { get; set; }

        [Required(ErrorMessage = "Ücret bilgisi zorunludur.")]
        [Range(0, 100000, ErrorMessage = "Geçerli bir ücret giriniz.")]
        [Column(TypeName = "decimal(18,2)")]        //virgün öncesi 18 basamak, virgül sonrası 2 basamaklı
        [Display(Name = "Ücret (₺)")]
        public decimal Ucret { get; set; }

        [Required]
        [Display(Name = "Klinik")]
        public int KlinikId { get; set; }

        [ForeignKey("KlinikId")]
        public Klinik? Klinik { get; set; }

        public ICollection<VeterinerHizmet> VeterinerHizmetler { get; set; } = new List<VeterinerHizmet>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}
