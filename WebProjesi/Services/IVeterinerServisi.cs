using WebProjesi.Models;

namespace WebProjesi.Services
{
    public interface IVeterinerServisi
    {
        Task<List<Veteriner>> VeterinerleriGetirAsync();
        Task<Veteriner?> VeterinerGetirByIdAsync(int id);
        Task VeterinerEkleAsync(Veteriner veteriner, List<int> seciliHizmetler);
        Task VeterinerGuncelleAsync(Veteriner veteriner, List<int> seciliHizmetler);
        Task<(bool basarili, string hataMesaji)> VeterinerSilAsync(int id);
        Task<(bool basarili, string hataMesaji)> MusaitZamaniEkleAsync(VeterinerMusaitMi musaitZaman);
        Task<(bool basarili, int VeterinerId, string hataMesaji)> MusaitZamaniSilAsync(int MusaitZamanId);
    }
}
