using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebProjesi.Models
{
    public record KlinikDto(
        int KlinikId,
        string KlinikAdi,
        string? AcilisSaati,
        string? KapanisSaati);

    public record KlinikDetayDto(
        int KlinikId,
        string KlinikAdi,
        string? AcilisSaati,
        string? KapanisSaati,
        List<HizmetDto> Hizmetler,
        List<VeterinerOzetDto> Veterinerler);

    public record HizmetDto(
        int HizmetId,
        string HizmetAdi,
        string? Aciklama,
        int HizmetSuresi,
        decimal Ucret,
        int KlinikId,
        string KlinikAdi);

    public record VeterinerOzetDto(
        int VeterinerId,
        string AdSoyad,
        string UzmanlikAlani);

    public record VeterinerDto(
        int VeterinerId,
        string AdSoyad,
        string UzmanlikAlani,
        int KlinikId,
        string KlinikAdi,
        List<string> Hizmetler,
        List<MusaitlikDto> Musaitlikler);

    public record MusaitlikDto(
        string Gun,
        string? BaslangicSaati,
        string? BitisSaati);

    public record AsiKaydiDto(
        int AsiKaydiId,
        string HayvanAdi,
        string AsiAdi,
        string AsiTarihi,
        string? SonrakiAsiTarihi,
        string Durum);

    public record RandevuDto(
        int RandevuId,
        string RandevuTarihi,
        int SureDakika,
        decimal Ucret,
        string Durum,
        string? MuayeneNotu,
        int EvcilHayvanId,
        string EvcilHayvanAdi,
        string? SahipEmail,
        int VeterinerId,
        string VeterinerAdi,
        string? KlinikAdi,
        int HizmetId,
        string HizmetAdi);

    public class RandevuOlusturApiRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir evcil hayvan ID giriniz.")]
        public int EvcilHayvanId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir veteriner ID giriniz.")]
        public int VeterinerId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir hizmet ID giriniz.")]
        public int HizmetId { get; set; }

        [Required(ErrorMessage = "Randevu tarihi ve saati zorunludur.")]
        public DateTime RandevuTarihi { get; set; }
    }

    public class RandevuDurumGuncelleApiRequest
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public RandevuDurumu YeniDurum { get; set; }
    }

    public record ApiMesajDto(bool Basarili, string Mesaj);
}