namespace WebProjesi.Models
{
    public class RaporViewModel
    {
        public DateOnly BaslangicTarihi { get; set; }
        public DateOnly BitisTarihi { get; set; }
        public int? SeciliKlinikId { get; set; }

        public int ToplamKlinik { get; set; }
        public int ToplamVeteriner { get; set; }
        public int ToplamHizmet { get; set; }
        public int ToplamEvcilHayvan { get; set; }

        public int ToplamRandevu { get; set; }
        public int BekleyenRandevu { get; set; }
        public int OnaylananRandevu { get; set; }
        public int TamamlananRandevu { get; set; }
        public int IptalEdilenRandevu { get; set; }

        public decimal TamamlananCiro { get; set; }
        public decimal BeklenenOnayliCiro { get; set; }

        public List<HizmetRaporSatiri> HizmetRaporu { get; set; } = new();
        public List<VeterinerRaporSatiri> VeterinerRaporu { get; set; } = new();
        public List<KlinikRaporSatiri> KlinikRaporu { get; set; } = new();
        public List<AsiUyariSatiri> GecikenAsilar { get; set; } = new();
        public List<AsiUyariSatiri> YaklasanAsilar { get; set; } = new();
    }

    public class HizmetRaporSatiri
    {
        public string HizmetAdi { get; set; } = string.Empty;
        public string KlinikAdi { get; set; } = string.Empty;
        public int RandevuSayisi { get; set; }
        public int TamamlananSayisi { get; set; }
        public decimal TamamlananCiro { get; set; }
    }

    public class VeterinerRaporSatiri
    {
        public string AdSoyad { get; set; } = string.Empty;
        public string UzmanlikAlani { get; set; } = string.Empty;
        public string KlinikAdi { get; set; } = string.Empty;
        public int ToplamRandevu { get; set; }
        public int TamamlananRandevu { get; set; }
        public int IptalEdilenRandevu { get; set; }
        public decimal TamamlananCiro { get; set; }
    }

    public class KlinikRaporSatiri
    {
        public int KlinikId { get; set; }
        public string KlinikAdi { get; set; } = string.Empty;
        public int VeterinerSayisi { get; set; }
        public int HizmetSayisi { get; set; }
        public int RandevuSayisi { get; set; }
        public decimal TamamlananCiro { get; set; }
    }

    public class AsiUyariSatiri
    {
        public int EvcilHayvanId { get; set; }
        public string HayvanAdi { get; set; } = string.Empty;
        public string Tur { get; set; } = string.Empty;
        public string SahipBilgisi { get; set; } = string.Empty;
        public string AsiAdi { get; set; } = string.Empty;
        public DateTime SonrakiAsiTarihi { get; set; }
        public int KalanGun { get; set; }
    }
}