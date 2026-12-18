using Microsoft.EntityFrameworkCore;
using System.Globalization;
using WebProjesi.Data;
using WebProjesi.Models;

namespace WebProjesi.Services
{
    public class RandevuServisi : IRandevuServisi
    {
        private readonly DBContext _context;

        public RandevuServisi(DBContext context)
        {
            _context = context;
        }

        public async Task<(bool Basarili, string Mesaj)> DurumGuncelleAsync(int randevuId, RandevuDurumu yeniDurum)
        {
            var randevu = await _context.Randevular.FirstOrDefaultAsync(r => r.RandevuId == randevuId);

            if (randevu == null || randevu.Durum == RandevuDurumu.IptalEdildi || randevu.Durum == RandevuDurumu.Tamamlandi)
            {
                return (false, "Aktif bir randevu bulunamadı.");
            }

            if (!Enum.IsDefined(typeof(RandevuDurumu), yeniDurum))
            {
                return (false, "Geçersiz randevu durumu.");
            }

            if (yeniDurum == RandevuDurumu.Beklemede)
            {
                return (false, "Randevu tekrar beklemede durumuna alınamaz.");
            }

            if (yeniDurum == RandevuDurumu.Tamamlandi && randevu.Durum != RandevuDurumu.Onaylandi)
            {
                return (false, "Randevuyu tamamlamak için önce onaylamanız gerekir.");
            }

            if (yeniDurum == RandevuDurumu.Onaylandi && randevu.Durum != RandevuDurumu.Beklemede)
            {
                return (false, "Yalnızca beklemedeki randevular onaylanabilir.");
            }

            randevu.Durum = yeniDurum;
            await _context.SaveChangesAsync();

            string durumMetni = yeniDurum switch
            {
                RandevuDurumu.Onaylandi => "onaylandı",
                RandevuDurumu.IptalEdildi => "iptal edildi / reddedildi",
                RandevuDurumu.Tamamlandi => "tamamlandı",
                _ => "güncellendi"
            };

            return (true, $"Randevu {durumMetni}.");
        }

        public async Task<(bool Basarili, string Mesaj)> MuayeneNotuKaydetAsync(int randevuId, string? muayeneNotu, bool tamamla)
        {
            var randevu = await _context.Randevular.FirstOrDefaultAsync(r => r.RandevuId == randevuId);
            if (randevu == null)
            {
                return (false, "Randevu bulunamadı.");
            }

            if (randevu.Durum == RandevuDurumu.Beklemede || randevu.Durum == RandevuDurumu.IptalEdildi)
            {
                return (false, "Yalnızca onaylanmış veya tamamlanmış randevulara muayene notu girilebilir.");
            }

            string? temizNot = muayeneNotu?.Trim();
            if (temizNot != null && temizNot.Length > 1000)
            {
                return (false, "Muayene notu en fazla 1000 karakter olabilir.");
            }

            randevu.MuayeneNotu = string.IsNullOrWhiteSpace(temizNot) ? null : temizNot;

            if (tamamla && randevu.Durum == RandevuDurumu.Onaylandi)
            {
                randevu.Durum = RandevuDurumu.Tamamlandi;
            }

            await _context.SaveChangesAsync();
            return (true, tamamla ? "Muayene notu kaydedildi ve randevu tamamlandı." : "Muayene notu kaydedildi.");
        }

        public async Task<Randevu?> RandevuGetirByIdAsync(int id)
        {
            return await _context.Randevular.Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip).Include(r => r.Veteriner).ThenInclude(v => v!.Klinik)
                .Include(r => r.Veteriner).ThenInclude(v => v!.Kullanici).Include(r => r.Hizmet).ThenInclude(h => h!.Klinik).FirstOrDefaultAsync(r => r.RandevuId == id);
        }

        public async Task<List<Randevu>> RandevulariGetirAsync(string? sahipId = null, string? veterinerKullaniciId = null, RandevuDurumu? durum = null)
        {
            var sorgu = _context.Randevular.Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip).Include(r => r.Veteriner)
                    .ThenInclude(v => v!.Klinik).Include(r => r.Hizmet).AsQueryable();

            if (!string.IsNullOrWhiteSpace(sahipId))
            {
                sorgu = sorgu.Where(r => r.EvcilHayvan != null && r.EvcilHayvan.SahipId == sahipId);
            }

            if (!string.IsNullOrWhiteSpace(veterinerKullaniciId))
            {
                sorgu = sorgu.Where(r => r.Veteriner != null && r.Veteriner.KullaniciId == veterinerKullaniciId);
            }

            if (durum.HasValue)
            {
                sorgu = sorgu.Where(r => r.Durum == durum.Value);
            }

            return await sorgu.OrderByDescending(r => r.RandevuTarihi).ToListAsync();
        }

        public async Task<(bool Basarili, string Mesaj)> RandevuOlusturAsync(Randevu randevu, string? aktifSahipId = null)
        {
            var hayvan = await _context.EvcilHayvanlar.FirstOrDefaultAsync(h => h.HayvanId == randevu.EvcilHayvanId);
            if (hayvan == null)
            {
                return (false, "Evcil hayvan bulunamadı.");
            }

            if (!string.IsNullOrWhiteSpace(aktifSahipId) && hayvan.SahipId != aktifSahipId)
            {
                return (false, "Yalnızca kendi evcil hayvanınız için randevu alabilirsiniz.");
            }

            var hizmet = await _context.Hizmetler.FirstOrDefaultAsync(h => h.HizmetId == randevu.HizmetId);
            if (hizmet == null || hizmet.HizmetSuresi <= 0)
            {
                return (false, "Geçerli bir hizmet seçiniz.");
            }

            var veteriner = await _context.Veterinerler.Include(v => v.Klinik).Include(v => v.VeterinerHizmetler).Include(v => v.MusaitlikDurumlari)
                    .FirstOrDefaultAsync(v => v.VeterinerId == randevu.VeterinerId);

            if (veteriner == null)
            {
                return (false, "Veteriner hekim bulunamadı.");
            }

            if (veteriner.KlinikId != hizmet.KlinikId || !veteriner.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmet.HizmetId))
            {
                return (false, "Seçilen veteriner hekim bu hizmeti vermiyor.");
            }

            DateTime baslangic = randevu.RandevuTarihi;
            DateTime bitis = baslangic.AddMinutes(hizmet.HizmetSuresi);

            if (baslangic <= DateTime.Now)
            {
                return (false, "Geçmiş bir tarih veya saate randevu alınamaz.");
            }

            if (bitis.Date != baslangic.Date)
            {
                return (false, "Randevu gece yarısını aşamaz.");
            }

            TimeOnly baslangicSaat = TimeOnly.FromDateTime(baslangic);
            TimeOnly bitisSaat = TimeOnly.FromDateTime(bitis);

            if (veteriner.Klinik?.AcilisSaati != null && veteriner.Klinik?.KapanisSaati != null)
            {
                if (baslangicSaat < veteriner.Klinik.AcilisSaati.Value || bitisSaat > veteriner.Klinik.KapanisSaati.Value)
                {
                    return (false, $"Randevu saati klinik çalışma saatleri ({veteriner.Klinik.AcilisSaati:HH:mm} - {veteriner.Klinik.KapanisSaati:HH:mm}) içinde olmalıdır.");
                }
            }

            bool musaitMi = veteriner.MusaitlikDurumlari.Any(m => m.Gun == baslangic.DayOfWeek && m.BaslangicSaati.HasValue && m.BitisSaati.HasValue && 
                baslangicSaat >= m.BaslangicSaati.Value && bitisSaat <= m.BitisSaati.Value);

            if (!musaitMi)
            {
                return (false, $"{veteriner.AdSoyad} seçilen gün ve saat aralığında müsait değil.");
            }

            DateTime gunBaslangic = baslangic.Date;
            DateTime gunSonu = gunBaslangic.AddDays(1);

            var hekimGunlukRandevular = await _context.Randevular
                .Where(r => r.VeterinerId == veteriner.VeterinerId && r.Durum != RandevuDurumu.IptalEdildi && r.RandevuTarihi >= gunBaslangic && r.RandevuTarihi < gunSonu)
                    .Select(r => new { r.RandevuTarihi, r.SureDakika }).ToListAsync();

            if (hekimGunlukRandevular.Any(r => baslangic < r.RandevuTarihi.AddMinutes(r.SureDakika) && bitis > r.RandevuTarihi))
            {
                return (false, "Seçilen saat aralığında veteriner hekimin başka bir randevusu bulunuyor.");
            }

            var hayvanGunlukRandevular = await _context.Randevular
                .Where(r => r.EvcilHayvanId == hayvan.HayvanId && r.Durum != RandevuDurumu.IptalEdildi && r.RandevuTarihi >= gunBaslangic && r.RandevuTarihi < gunSonu)
                    .Select(r => new { r.RandevuTarihi, r.SureDakika }).ToListAsync();

            if (hayvanGunlukRandevular.Any(r => baslangic < r.RandevuTarihi.AddMinutes(r.SureDakika) && bitis > r.RandevuTarihi))
            {
                return (false, $"{hayvan.Ad} için seçilen saat aralığında zaten başka bir randevu mevcut.");
            }

            // Süre, ücret ve başlangıç durumu formdan alınmaz; sunucuda güvenle atanır
            randevu.SureDakika = hizmet.HizmetSuresi;
            randevu.Ucret = hizmet.Ucret;
            randevu.Durum = RandevuDurumu.Beklemede;
            randevu.MuayeneNotu = null;

            _context.Randevular.Add(randevu);
            await _context.SaveChangesAsync();

            return (true, $"{hayvan.Ad} için {baslangic:dd.MM.yyyy HH:mm} tarihli randevu talebiniz oluşturuldu (Onay bekliyor).");
        }

        public async Task<(bool Basarili, string Mesaj)> RandevuSilAsync(int id)
        {
            var randevu = await _context.Randevular.FirstOrDefaultAsync(r => r.RandevuId == id);
            if (randevu == null)
            {
                return (false, "Randevu bulunamadı.");
            }

            _context.Randevular.Remove(randevu);
            await _context.SaveChangesAsync();
            return (true, "Randevu kaydı sistemden silindi.");
        }

        public async Task<(bool Basarili, string Mesaj, List<TimeOnly> Saatler)> UygunSaatleriGetirAsync(int veterinerId, int hizmetId, DateOnly tarih)
        {
            var saatler = new List<TimeOnly>();

            if (tarih < DateOnly.FromDateTime(DateTime.Today))
            {
                return (false, "Geçmiş bir tarih için randevu alınamaz.", saatler);
            }

            var hizmet = await _context.Hizmetler.FirstOrDefaultAsync(h => h.HizmetId == hizmetId);
            if (hizmet == null || hizmet.HizmetSuresi <= 0)
            {
                return (false, "Geçerli bir hizmet bulunamadı.", saatler);
            }

            var veteriner = await _context.Veterinerler.Include(v => v.Klinik).Include(v => v.VeterinerHizmetler).Include(v => v.MusaitlikDurumlari)
                    .FirstOrDefaultAsync(v => v.VeterinerId == veterinerId);

            if (veteriner == null)
            {
                return (false, "Veteriner hekim bulunamadı.", saatler);
            }

            if (veteriner.KlinikId != hizmet.KlinikId || !veteriner.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId))
            {
                return (false, "Seçilen veteriner hekim bu hizmeti vermiyor.", saatler);
            }

            var gun = tarih.DayOfWeek;
            var gunlukMusaitlikler = veteriner.MusaitlikDurumlari.Where(m => m.Gun == gun && m.BaslangicSaati.HasValue && m.BitisSaati.HasValue).OrderBy(m => m.BaslangicSaati).ToList();

            if (!gunlukMusaitlikler.Any())
            {
                var trKultur = new CultureInfo("tr-TR");
                var gunAdi = trKultur.DateTimeFormat.GetDayName(gun);
                return (true, $"Seçilen hekim {gunAdi} günleri çalışmıyor.", saatler);
            }

            DateTime gunBaslangic = tarih.ToDateTime(TimeOnly.MinValue);
            DateTime gunSonu = gunBaslangic.AddDays(1);

            var mevcutRandevular = await _context.Randevular
                .Where(r => r.VeterinerId == veterinerId&& r.Durum != RandevuDurumu.IptalEdildi&& r.RandevuTarihi >= gunBaslangic&& r.RandevuTarihi < gunSonu)
                    .Select(r => new { r.RandevuTarihi, r.SureDakika }).ToListAsync();

            int sure = hizmet.HizmetSuresi;
            int adim = sure < 30 ? sure : 30;
            DateTime simdi = DateTime.Now;

            foreach (var aralik in gunlukMusaitlikler)
            {
                TimeOnly baslangicSaat = aralik.BaslangicSaati!.Value;
                TimeOnly bitisSaat = aralik.BitisSaati!.Value;

                if (veteriner.Klinik?.AcilisSaati != null && baslangicSaat < veteriner.Klinik.AcilisSaati.Value)
                {
                    baslangicSaat = veteriner.Klinik.AcilisSaati.Value;
                }

                if (veteriner.Klinik?.KapanisSaati != null && bitisSaat > veteriner.Klinik.KapanisSaati.Value)
                {
                    bitisSaat = veteriner.Klinik.KapanisSaati.Value;
                } 

                // TimeOnly gece yarısı taşmasını önlemek için DateTime üzerinden ilerlenir
                DateTime slot = tarih.ToDateTime(baslangicSaat);
                DateTime aralikSonu = tarih.ToDateTime(bitisSaat);

                while (slot.AddMinutes(sure) <= aralikSonu)
                {
                    if (slot > simdi)
                    {
                        DateTime slotBitis = slot.AddMinutes(sure);
                        bool cakisiyor = mevcutRandevular.Any(r => slot < r.RandevuTarihi.AddMinutes(r.SureDakika) && slotBitis > r.RandevuTarihi);

                        if (!cakisiyor)
                        {
                            saatler.Add(TimeOnly.FromDateTime(slot));
                        }
                    }

                    slot = slot.AddMinutes(adim);
                }
            }

            saatler = saatler.Distinct().OrderBy(s => s).ToList();

            string mesaj = saatler.Any() ? $"{saatler.Count} uygun saat bulundu." : "Seçilen tarihte uygun saat kalmadı.";

            return (true, mesaj, saatler);
        }

        public async Task<bool> VeterinerProfiliVarMiAsync(string kullaniciId)
        {
            return await _context.Veterinerler.AnyAsync(v => v.KullaniciId == kullaniciId);
        }
    }
}
