using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebProjesi.Models
{
    public class VeterinerHizmet        //veterinerlerle hizmetlerini birleştirmek için var
    {
        [Key]
        public int Id { get; set; }

        public int VeterinerId { get; set; }
        [ForeignKey("VeterinerId")]
        public Veteriner? Veteriner { get; set; }

        public int HizmetId { get; set; }
        [ForeignKey("HizmetId")]
        public Hizmet? Hizmet { get; set; }
    }
}
