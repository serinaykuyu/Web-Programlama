using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebProjesi.Models
{
    public class EvcilHayvan
    {
        [Key]
        public int HayvanId { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(60)]
        [Display(Name = "Hayvan Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür bilgisi zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Tür")]
        public string Tur { get; set; } = string.Empty; // Kedi, Köpek, Kuş vb.

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Irk")]
        public string Irk { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateOnly? DogumTarihi { get; set; }

        [Required(ErrorMessage = "Ağırlık bilgisi zorunludur.")]
        [Range(0.001, 500, ErrorMessage = "Lütfen geçerli bir kilo girin.")]
        [Display(Name = "Ağırlık")]
        public double Kilo { get; set; }

        // Hayvan sahibine bağlayan alan (Authorization kontrolü için)
        [Required]
        public string SahipId { get; set; } = string.Empty;

        [ForeignKey("SahipId")]
        public Kullanici? Sahip { get; set; }

        public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();  //bir hayvanın birden fazla aşı kaydı olabilir
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}
