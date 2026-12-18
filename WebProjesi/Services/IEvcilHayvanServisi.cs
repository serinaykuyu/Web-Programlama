using WebProjesi.Models;

namespace WebProjesi.Services
{
    public interface IEvcilHayvanServisi
    {
        Task<List<EvcilHayvan>> HayvanlariGetirAsync(string? sahipId = null);
        Task<EvcilHayvan?> HayvanGetirByIdAsync(int id);
        Task<(bool Basarili, string Mesaj)> HayvanEkleAsync(EvcilHayvan hayvan);
        Task<(bool Basarili, string Mesaj)> HayvanGuncelleAsync(EvcilHayvan hayvan);
        Task<(bool Basarili, string Mesaj)> HayvanSilAsync(int id);

        Task<AsiKaydi?> AsiGetirByIdAsync(int asiKaydiId);
        Task<List<AsiKaydi>> AsiTakvimiGetirAsync(string hayvanAdi, string? sahipId = null);
        Task<(bool Basarili, string Mesaj)> AsiEkleAsync(AsiKaydi asiKaydi);
        Task<(bool Basarili, int HayvanId, string Mesaj)> AsiGuncelleAsync(AsiKaydi asiKaydi);
        Task<(bool Basarili, int HayvanId, string Mesaj)> AsiSilAsync(int asiKaydiId);
    }
}
