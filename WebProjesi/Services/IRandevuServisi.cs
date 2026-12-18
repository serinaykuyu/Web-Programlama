using WebProjesi.Models;

namespace WebProjesi.Services
{
    public interface IRandevuServisi
    {
        Task<List<Randevu>> RandevulariGetirAsync(string? sahipId = null, string? veterinerKullaniciId = null, RandevuDurumu? durum = null);
        Task<Randevu?> RandevuGetirByIdAsync(int id);
        Task<bool> VeterinerProfiliVarMiAsync(string kullaniciId);
        Task<(bool Basarili, string Mesaj, List<TimeOnly> Saatler)> UygunSaatleriGetirAsync(int veterinerId, int hizmetId, DateOnly tarih);
        Task<(bool Basarili, string Mesaj)> RandevuOlusturAsync(Randevu randevu, string? aktifSahipId = null);
        Task<(bool Basarili, string Mesaj)> DurumGuncelleAsync(int randevuId, RandevuDurumu yeniDurum);
        Task<(bool Basarili, string Mesaj)> MuayeneNotuKaydetAsync(int randevuId, string? muayeneNotu, bool tamamla);
        Task<(bool Basarili, string Mesaj)> RandevuSilAsync(int id);
    }
}
