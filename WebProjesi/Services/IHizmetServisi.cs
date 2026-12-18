using WebProjesi.Models;

namespace WebProjesi.Services
{
    public interface IHizmetServisi
    {
        Task<List<Hizmet>> GetHizmetlerAsync();
        Task<Hizmet?> GetHizmetByIdAsync(int id);
        Task HizmetEkleAsync(Hizmet hizmet);
        Task HizmetGuncelleAsync(Hizmet hizmet);
        Task<(bool Basarili, string Mesaj)> HizmetSilAsync(int id);
    }
}
