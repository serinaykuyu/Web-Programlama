using Microsoft.EntityFrameworkCore;
using WebProjesi.Data;
using WebProjesi.Models;

namespace WebProjesi.Services
{
    public class VeterinerServisi : IVeterinerServisi
    {
        private readonly DBContext _context;
        public VeterinerServisi(DBContext context)
        {
            _context = context;
        }

        public async Task<(bool basarili, string hataMesaji)> MusaitZamaniEkleAsync(VeterinerMusaitMi musaitZaman)
        {
            if(musaitZaman.BaslangicSaati == null || musaitZaman.BitisSaati == null)
            {
                return (false, "Başlangıç ve bitiş saatleri zorunludur.");
            }

            if (musaitZaman.BaslangicSaati >= musaitZaman.BitisSaati)
            {
                return (false, "Başlangıç saati bitiş saatinden önce olmalıdır.");
            }

            var veteriner = await _context.Veterinerler.Include(v => v.Klinik).FirstOrDefaultAsync(v => v.VeterinerId == musaitZaman.VeterinerId);

            if(veteriner == null)
            {
                return (false, "Veteriner hekim bulunamadı.");
            }

            if(veteriner.Klinik?.AcilisSaati != null && veteriner.Klinik?.KapanisSaati != null)
            {
                if(musaitZaman.BaslangicSaati < veteriner.Klinik.AcilisSaati || musaitZaman.BitisSaati > veteriner.Klinik.KapanisSaati)
                {
                    return (false, $"Saatler kliniğin çalışma saatleri ({veteriner.Klinik.AcilisSaati:HH:mm}-{veteriner.Klinik.KapanisSaati:HH:mm}) içerisinde olmalıdır.");
                }
            }

            bool cakisiyorMu = await _context.VeterinerMusaitlikler.AnyAsync(m => m.VeterinerId == musaitZaman.VeterinerId && m.Gun == musaitZaman.Gun &&
                musaitZaman.BaslangicSaati < m.BitisSaati && musaitZaman.BitisSaati > m.BaslangicSaati);

            if (cakisiyorMu)
            {
                return (false, "Seçilen gün için bu saat aralığı mevcut değil.");
            }

            _context.VeterinerMusaitlikler.Add(musaitZaman);
            await _context.SaveChangesAsync();
            return (true, "Veterinerin müsait olduğu zaman dilimi eklenmiştir.");
        }

        public async Task<(bool basarili, int VeterinerId, string hataMesaji)> MusaitZamaniSilAsync(int MusaitZamanId)
        {
            var kayit = await _context.VeterinerMusaitlikler.FindAsync(MusaitZamanId);
            if (kayit == null)
            {
                return (false, 0, "Müsait zaman dilimi bulunamadı.");
            }

            int veterinerId = kayit.VeterinerId;
            _context.VeterinerMusaitlikler.Remove(kayit);
            await _context.SaveChangesAsync();
            return (true, veterinerId, "Müsait zaman dilimi silindi.");
        }

        public async Task VeterinerEkleAsync(Veteriner veteriner, List<int> seciliHizmetler)
        {
            _context.Veterinerler.Add(veteriner);
            await _context.SaveChangesAsync();

            if(seciliHizmetler != null && seciliHizmetler.Any())
            {
                var gecerliHizmetlerinId = await _context.Hizmetler.Where(h => h.KlinikId == veteriner.KlinikId && seciliHizmetler.Contains(h.HizmetId))
                    .Select(h => h.HizmetId).ToListAsync();

                foreach (var hizmetId in gecerliHizmetlerinId)
                {
                    _context.VeterinerHizmetler.Add(new VeterinerHizmet
                    {
                        VeterinerId = veteriner.VeterinerId,
                        HizmetId = hizmetId
                    });
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Veteriner?> VeterinerGetirByIdAsync(int id)
        {
            return await _context.Veterinerler.Include(v => v.Klinik).Include(v => v.Kullanici).Include(v => v.VeterinerHizmetler).
                ThenInclude(vh => vh.Hizmet).Include(v => v.MusaitlikDurumlari).FirstOrDefaultAsync(v => v.VeterinerId == id);
        }

        public async Task VeterinerGuncelleAsync(Veteriner veteriner, List<int> seciliHizmetler)
        {
            var mevcut = await _context.Veterinerler.FirstOrDefaultAsync(v => v.VeterinerId == veteriner.VeterinerId);
            if (mevcut == null) return;

            mevcut.AdSoyad = veteriner.AdSoyad;
            mevcut.UzmanlikAlani = veteriner.UzmanlikAlani;
            mevcut.KlinikId = veteriner.KlinikId;
            mevcut.KullaniciId = veteriner.KullaniciId;

            var eskiHizmetler = await _context.VeterinerHizmetler.Where(vh => vh.VeterinerId == veteriner.VeterinerId).ToListAsync();
            _context.VeterinerHizmetler.RemoveRange(eskiHizmetler);         //eskileri aldık listeye koyduk ve şimdi o listedeki elemanların hepsini çıkartıyoruz

            if(seciliHizmetler != null && seciliHizmetler.Any())    //yoksalar
            {
                var gecerliHizmetlerinId = await _context.Hizmetler.Where(h => h.KlinikId == veteriner.KlinikId && seciliHizmetler.Contains(h.HizmetId))
                    .Select(h => h.HizmetId).ToListAsync();

                foreach(var hizmetId in gecerliHizmetlerinId)
                {
                    _context.VeterinerHizmetler.Add(new VeterinerHizmet
                    {
                        VeterinerId = veteriner.VeterinerId, 
                        HizmetId = hizmetId
                    });
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task<List<Veteriner>> VeterinerleriGetirAsync()
        {
            return await _context.Veterinerler.Include(v => v.Klinik).Include(v => v.Kullanici).Include(v => v.VeterinerHizmetler).
                ThenInclude(vh => vh.Hizmet).Include(v => v.MusaitlikDurumlari).ToListAsync();
        }

        public async Task<(bool basarili, string hataMesaji)> VeterinerSilAsync(int id)
        {
            var veteriner = await _context.Veterinerler.FirstOrDefaultAsync(v => v.VeterinerId == id);
            if(veteriner == null)
            {
                return (false, "Veteriner bulunamadı.");
            }

            var randevuSayisi = await _context.Randevular.CountAsync(r => r.VeterinerId == id);
            if (randevuSayisi > 0)
            {
                return (false, $"{veteriner.AdSoyad} adına kayıtlı {randevuSayisi} adet randevu olduğu için silinemez.");
            }

            var hizmetIliskileri = await _context.VeterinerHizmetler.Where(vh => vh.VeterinerId == id).ToListAsync();
            _context.VeterinerHizmetler.RemoveRange(hizmetIliskileri);

            var musaitlikler = await _context.VeterinerMusaitlikler.Where(m => m.VeterinerId == id).ToListAsync();
            _context.VeterinerMusaitlikler.RemoveRange(musaitlikler);

            _context.Veterinerler.Remove(veteriner);
            await _context.SaveChangesAsync();

            return (true, $"{veteriner.AdSoyad} sistemden silindi.");
        }
    }
}
