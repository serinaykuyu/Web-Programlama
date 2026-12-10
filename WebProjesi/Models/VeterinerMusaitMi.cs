using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebProjesi.Models
{
    public class VeterinerMusaitMi
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VeterinerId { get; set; }

        [ForeignKey("VeterinerId")]
        public Veteriner? Veteriner { get; set; }

        [Required(ErrorMessage = "Gün seçimi zorunludur.")]
        [Display(Name = "Gün")]
        public DayOfWeek Gun { get; set; }

        [Required(ErrorMessage = "Başlangıç saati zorunludur.")]
        [Display(Name = "Başlangıç Saati")]
        public TimeOnly? BaslangicSaati { get; set; }

        [Required(ErrorMessage = "Bitiş saati zorunludur.")]
        [Display(Name = "Bitiş Saati")]
        public TimeOnly? BitisSaati { get; set; }
    }
}
