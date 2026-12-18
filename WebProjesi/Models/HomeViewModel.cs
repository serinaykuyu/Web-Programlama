namespace WebProjesi.Models
{
    public class HomeViewModel
    {
        public int KlinikSayisi { get; set; }
        public int VeterinerSayisi { get; set; }
        public int HizmetSayisi { get; set; }
        public List<Klinik> Klinikler { get; set; } = new();
    }
}
