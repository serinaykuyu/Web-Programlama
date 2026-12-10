using System.ComponentModel.DataAnnotations;

namespace WebProjesi.Models
{
    public class Klinik
    {
        [Key]
        public int KlinikId { get; set; }

        [Required(ErrorMessage = "Klinik adı girmek zorunludur.")]
        [StringLength(100, ErrorMessage = "Klinik adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Klinik Adı")]
        public string KlinikAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açılış saati zorunludur.")]
        [Display(Name = "Açılış Saati")]
        public TimeOnly? AcilisSaati { get; set; }

        [Required(ErrorMessage = "Kapanış saati zorunludur.")]
        [Display(Name = "Kapanış Saati")]
        public TimeOnly? KapanisSaati { get; set; }

        public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();    //hizmetleri alıyor
        public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();   //her kliniğin veterinerleri var, onları alıyor
    }
}
