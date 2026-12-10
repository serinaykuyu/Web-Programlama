using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebProjesi.Models
{
    public class Veteriner
    {
        [Key]
        public int VeterinerId { get; set; }

        [Required(ErrorMessage = "Hekim adı soyadı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty; // Küçük hayvan, egzotik hayvan, cerrahi, dermatoloji vb.

        [Required]
        [Display(Name = "Klinik")]
        public int KlinikId { get; set; }

        [ForeignKey("KlinikId")]
        public Klinik? Klinik { get; set; }

        // Veteriner rolüyle giriş yapan kullanıcının kendi randevularını görebilmesi için
        public string? KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }

        public ICollection<VeterinerHizmet> VeterinerHizmetler { get; set; } = new List<VeterinerHizmet>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
        public ICollection<VeterinerMusaitMi> MusaitlikDurumlari { get; set; } = new List<VeterinerMusaitMi>();
    }
}
