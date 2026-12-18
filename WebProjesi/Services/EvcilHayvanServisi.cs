using Microsoft.EntityFrameworkCore;
using WebProjesi.Data;
using WebProjesi.Models;

namespace WebProjesi.Services
{
    public class EvcilHayvanServisi : IEvcilHayvanServisi
    {
        private readonly DBContext _context;

        public EvcilHayvanServisi(DBContext context)
        {
            _context = context;
        }

        public async Task<List<EvcilHayvan>> HayvanlariGetirAsync(string? sahipId = null)
        {
            var sorgu = _context.EvcilHayvanlar
                .Include(h => h.Sahip)
                .Include(h => h.AsiKayitlari)
                .Include(h => h.Randevular)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(sahipId))
            {
                sorgu = sorgu.Where(h => h.SahipId == sahipId);
            }

            return await sorgu.OrderBy(h => h.Ad).ToListAsync();
        }

        public async Task<EvcilHayvan?> HayvanGetirByIdAsync(int id)
        {
            return await _context.EvcilHayvanlar
                .Include(h => h.Sahip)
                .Include(h => h.AsiKayitlari)
                .Include(h => h.Randevular)
                    .ThenInclude(r => r.Hizmet)
                .Include(h => h.Randevular)
                    .ThenInclude(r => r.Veteriner)
                .FirstOrDefaultAsync(h => h.HayvanId == id);
        }

        public async Task<(bool Basarili, string Mesaj)> HayvanEkleAsync(EvcilHayvan hayvan)
        {
            if (hayvan.DogumTarihi.HasValue && hayvan.DogumTarihi.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Doğum tarihi bugünden ileri bir tarih olamaz.");
            }

            _context.EvcilHayvanlar.Add(hayvan);
            await _context.SaveChangesAsync();
            return (true, $"{hayvan.Ad} sisteme kaydedildi.");
        }

        public async Task<(bool Basarili, string Mesaj)> HayvanGuncelleAsync(EvcilHayvan hayvan)
        {
            if (hayvan.DogumTarihi.HasValue && hayvan.DogumTarihi.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Doğum tarihi bugünden ileri bir tarih olamaz.");
            }

            var mevcut = await _context.EvcilHayvanlar.FirstOrDefaultAsync(h => h.HayvanId == hayvan.HayvanId);
            if (mevcut == null)
            {
                return (false, "Evcil hayvan kaydı bulunamadı.");
            }

            // SahipId kasıtlı olarak güncellenmez; formdan manipüle edilmesi engellenir
            mevcut.Ad = hayvan.Ad;
            mevcut.Tur = hayvan.Tur;
            mevcut.Irk = hayvan.Irk;
            mevcut.DogumTarihi = hayvan.DogumTarihi;
            mevcut.Kilo = hayvan.Kilo;

            await _context.SaveChangesAsync();
            return (true, $"{mevcut.Ad} bilgileri güncellendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> HayvanSilAsync(int id)
        {
            var hayvan = await _context.EvcilHayvanlar.FirstOrDefaultAsync(h => h.HayvanId == id);
            if (hayvan == null)
            {
                return (false, "Evcil hayvan bulunamadı.");
            }

            var randevuSayisi = await _context.Randevular.CountAsync(r => r.EvcilHayvanId == id);
            if (randevuSayisi > 0)
            {
                return (false, $"{hayvan.Ad} adına kayıtlı {randevuSayisi} adet randevu bulunduğu için silinemez.");
            }

            var asilar = await _context.AsiKayitlari.Where(a => a.EvcilHayvanId == id).ToListAsync();
            _context.AsiKayitlari.RemoveRange(asilar);

            _context.EvcilHayvanlar.Remove(hayvan);
            await _context.SaveChangesAsync();

            return (true, $"{hayvan.Ad} ve ilişkili aşı kayıtları silindi.");
        }

        public async Task<AsiKaydi?> AsiGetirByIdAsync(int asiKaydiId)
        {
            return await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.AsiKaydiId == asiKaydiId);
        }

        public async Task<List<AsiKaydi>> AsiTakvimiGetirAsync(string hayvanAdi, string? sahipId = null)
        {
            var arananAd = hayvanAdi.Trim().ToLower();

            var sorgu = _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Where(a => a.EvcilHayvan != null && a.EvcilHayvan.Ad.ToLower() == arananAd);

            if (!string.IsNullOrWhiteSpace(sahipId))
            {
                sorgu = sorgu.Where(a => a.EvcilHayvan!.SahipId == sahipId);
            }

            return await sorgu.OrderByDescending(a => a.AsiTarihi).ToListAsync();
        }

        public async Task<(bool Basarili, string Mesaj)> AsiEkleAsync(AsiKaydi asiKaydi)
        {
            var hayvanVarMi = await _context.EvcilHayvanlar.AnyAsync(h => h.HayvanId == asiKaydi.EvcilHayvanId);
            if (!hayvanVarMi)
            {
                return (false, "Evcil hayvan bulunamadı.");
            }

            if (asiKaydi.SonrakiAsiTarihi.HasValue && asiKaydi.SonrakiAsiTarihi.Value.Date < asiKaydi.AsiTarihi.Date)
            {
                return (false, "Bir sonraki doz tarihi, aşının yapıldığı tarihten önce olamaz.");
            }

            _context.AsiKayitlari.Add(asiKaydi);
            await _context.SaveChangesAsync();
            return (true, $"{asiKaydi.AsiAdi} aşı kaydı eklendi.");
        }

        public async Task<(bool Basarili, int HayvanId, string Mesaj)> AsiGuncelleAsync(AsiKaydi asiKaydi)
        {
            if (asiKaydi.SonrakiAsiTarihi.HasValue && asiKaydi.SonrakiAsiTarihi.Value.Date < asiKaydi.AsiTarihi.Date)
            {
                return (false, asiKaydi.EvcilHayvanId, "Bir sonraki doz tarihi, aşının yapıldığı tarihten önce olamaz.");
            }

            var mevcut = await _context.AsiKayitlari.FirstOrDefaultAsync(a => a.AsiKaydiId == asiKaydi.AsiKaydiId);
            if (mevcut == null)
            {
                return (false, 0, "Aşı kaydı bulunamadı.");
            }

            mevcut.AsiAdi = asiKaydi.AsiAdi;
            mevcut.AsiTarihi = asiKaydi.AsiTarihi;
            mevcut.SonrakiAsiTarihi = asiKaydi.SonrakiAsiTarihi;

            await _context.SaveChangesAsync();
            return (true, mevcut.EvcilHayvanId, $"{mevcut.AsiAdi} aşı kaydı güncellendi.");
        }

        public async Task<(bool Basarili, int HayvanId, string Mesaj)> AsiSilAsync(int asiKaydiId)
        {
            var asi = await _context.AsiKayitlari.FindAsync(asiKaydiId);
            if (asi == null)
            {
                return (false, 0, "Aşı kaydı bulunamadı.");
            }

            int hayvanId = asi.EvcilHayvanId;
            _context.AsiKayitlari.Remove(asi);
            await _context.SaveChangesAsync();
            return (true, hayvanId, "Aşı kaydı silindi.");
        }
    }
}
