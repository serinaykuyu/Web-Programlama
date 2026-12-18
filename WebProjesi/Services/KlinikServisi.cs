using Microsoft.EntityFrameworkCore;
using WebProjesi.Data;
using WebProjesi.Models;

namespace WebProjesi.Services
{
    public class KlinikServisi : IKlinikServisi
    {
        private readonly DBContext _context;    //Controller veritabanıyla doğrudan konuşmak yerine araya koyduğumuz servis katmanı üzerinden işlem yapar. o yüzden controllerdan silip buraya eklendi
        public KlinikServisi(DBContext context)
        {
            _context = context;
        }
        public async Task<List<Klinik>> GetKliniklerAsync()
        {
            return await _context.Klinikler.ToListAsync();
        }
        public async Task<Klinik?> GetKlinikByIdAsync(int id)
        {
            //return await _context.Klinikler.FindAsync(id); bunu visual studio kendisi yazdı ama sadece 1 arama yapabilir FirstOrDefaultAsync bizim kullanımıza daha uygundur(ilişkili veriler de çekilir)
            return await _context.Klinikler.FirstOrDefaultAsync(k => k.KlinikId == id);
        }
        public async Task<Klinik?> GetKlinikDetayAsync(int id)
        {
            return await _context.Klinikler
                .Include(k=>k.Veterinerler)
                .Include(k => k.Hizmetler) // Klinik ile ilişkili hayvanları da getir
                .FirstOrDefaultAsync(k => k.KlinikId == id);
        }
        public async Task KlinikEkleAsync(Klinik klinik)
        {
            _context.Klinikler.Add(klinik);
            await _context.SaveChangesAsync();
        }
        public async Task KlinikGuncelleAsync(Klinik klinik)
        {
            var mevcut = await _context.Klinikler.FirstOrDefaultAsync(k => k.KlinikId == klinik.KlinikId);
            if (mevcut == null) return;

            mevcut.KlinikAdi = klinik.KlinikAdi;
            mevcut.AcilisSaati = klinik.AcilisSaati;
            mevcut.KapanisSaati = klinik.KapanisSaati;
            await _context.SaveChangesAsync();
        }
        public async Task<(bool Basarili, string Mesaj)> KlinikSilAsync(int id)
        {
            var klinik = await _context.Klinikler.FirstOrDefaultAsync(k => k.KlinikId == id);
            if (klinik == null)
            {
                return (false, "Klinik bulunamadı, lütfen var olan bir klinik seçiniz.");
            }

            var veterinerSayisi = await _context.Veterinerler.CountAsync(k => k.KlinikId == id);
            if (veterinerSayisi > 0)
            {
                return (false, $"{klinik.KlinikAdi} adlı kliniğe bağlı {veterinerSayisi} adet veteriner var. Önce veterinerleri silin.");
            }
            var hizmetSayisi = await _context.Hizmetler.CountAsync(k => k.KlinikId == id);
            if(hizmetSayisi > 0)
            {
                return (false, $"{klinik.KlinikAdi} adlı kliniğe bağlı {hizmetSayisi} adet hizmet var. Önce hizmetleri silin.");
            }

            _context.Klinikler.Remove(klinik);
            await _context.SaveChangesAsync();
            return (true, $"{klinik.KlinikAdi} adlı klinik başarıyla silindi.");
        }
    }
}
