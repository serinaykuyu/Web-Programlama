using Microsoft.EntityFrameworkCore;
using WebProjesi.Data;
using WebProjesi.Models;

namespace WebProjesi.Services
{
    public class HizmetServisi : IHizmetServisi
    {
        private readonly DBContext _context;
        public HizmetServisi(DBContext context)
        {
            _context = context;
        }

        public async Task<Hizmet?> GetHizmetByIdAsync(int id)
        {
            return await _context.Hizmetler.Include(h => h.Klinik).FirstOrDefaultAsync(h => h.HizmetId == id);
        }

        public async Task<List<Hizmet>> GetHizmetlerAsync()
        {
            return await _context.Hizmetler.Include(h => h.Klinik).ToListAsync();    //hizmet listesinde kliniğin adı görünmesi için onu da include ediyoruz
        }

        public async Task HizmetEkleAsync(Hizmet hizmet)
        {
            _context.Hizmetler.Add(hizmet);
            await _context.SaveChangesAsync();
        }

        public async Task HizmetGuncelleAsync(Hizmet hizmet)
        {
            var mevcut = await _context.Hizmetler.FirstOrDefaultAsync(h => h.HizmetId == hizmet.HizmetId);
            if (mevcut == null) return;

            mevcut.HizmetAdi = hizmet.HizmetAdi;
            mevcut.Aciklama = hizmet.Aciklama;
            mevcut.HizmetSuresi = hizmet.HizmetSuresi;
            mevcut.Ucret = hizmet.Ucret;
            mevcut.KlinikId = hizmet.KlinikId;
            await _context.SaveChangesAsync();
        }

        public async Task<(bool Basarili, string Mesaj)> HizmetSilAsync(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet == null)
            {
                return (false, "Hizmet bulunamadı.");
            }

            var randevuSayisi = await _context.Randevular.CountAsync(r => r.HizmetId == id);
            if (randevuSayisi > 0)
            {
                return (false, $"{hizmet.HizmetAdi} hizmetine bağlı {randevuSayisi} adet randevu bulunduğu için silinemez.");
            }

            var veterinerIliskileri = await _context.VeterinerHizmetler.Where(vh => vh.HizmetId == id).ToListAsync();
            _context.VeterinerHizmetler.RemoveRange(veterinerIliskileri);

            _context.Hizmetler.Remove(hizmet);
            await _context.SaveChangesAsync();
            return (true, $"{hizmet.HizmetAdi} hizmeti silindi.");
        }
    }
}