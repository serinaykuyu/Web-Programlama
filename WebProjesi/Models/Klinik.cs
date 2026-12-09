using System.ComponentModel.DataAnnotations;

namespace WebProjesi.Models
{
    public class Klinik
    {
        [Key]
        public int KlinikId { get; set; }

        public string KlinikAdi { get; set; } = string.Empty;

        
    }
}
