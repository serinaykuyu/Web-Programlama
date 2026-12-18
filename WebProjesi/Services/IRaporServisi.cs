using WebProjesi.Models;

namespace WebProjesi.Services
{
    public interface IRaporServisi
    {
        Task<RaporViewModel> RaporGetirAsync(DateOnly baslangicTarihi, DateOnly bitisTarihi, int? klinikId = null);
    }
}
