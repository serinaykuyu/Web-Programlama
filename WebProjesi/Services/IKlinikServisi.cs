using WebProjesi.Models;

namespace WebProjesi.Services
//api veya mcp üzerinden silme yapılırsa korumak için (ödevde isteniyor) interface oluşturuldu. KlinikController.cs'de kullanılacak
{
    public interface IKlinikServisi
    {
        Task<List<Klinik>> GetKliniklerAsync();     //tğm klinikler
        Task<Klinik?> GetKlinikByIdAsync(int id);    //specific bir kliniği getirir
        Task<Klinik?> GetKlinikDetayAsync(int id);  //klinik detayını getirir
        Task KlinikEkleAsync(Klinik klinik);
        Task KlinikGuncelleAsync(Klinik klinik);
        Task<(bool Basarili, string Mesaj)> KlinikSilAsync(int id);  //silme işlemi başarılı mı değil mi ve mesaj döndürür
    }
}
