using Microsoft.EntityFrameworkCore;
using WebProjesi.Data;
using WebProjesi.Models;

namespace WebProjesi.Services
{
    public class RaporServisi : IRaporServisi
    {
        private readonly DBContext _context;

        public RaporServisi(DBContext context)
        {
            _context = context;
        }

        public async Task<RaporViewModel> RaporGetirAsync(DateOnly baslangicTarihi, DateOnly bitisTarihi, int? klinikId = null)
        {
            if (bitisTarihi < baslangicTarihi)
            {
                (baslangicTarihi, bitisTarihi) = (bitisTarihi, baslangicTarihi);
            }

            DateTime aralikBaslangic = baslangicTarihi.ToDateTime(TimeOnly.MinValue);
            DateTime aralikBitis = bitisTarihi.AddDays(1).ToDateTime(TimeOnly.MinValue);

            var klinikler = await _context.Klinikler
                .AsNoTracking()
                .Include(k => k.Veterinerler)
                .Include(k => k.Hizmetler)
                .OrderBy(k => k.KlinikAdi)
                .ToListAsync();

            var filtreliKlinikler = klinikId.HasValue
                ? klinikler.Where(k => k.KlinikId == klinikId.Value).ToList()
                : klinikler;

            var randevuSorgu = _context.Randevular
                .AsNoTracking()
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                    .ThenInclude(v => v!.Klinik)
                .Where(r => r.RandevuTarihi >= aralikBaslangic && r.RandevuTarihi < aralikBitis);

            if (klinikId.HasValue)
            {
                randevuSorgu = randevuSorgu.Where(r => r.Veteriner != null && r.Veteriner.KlinikId == klinikId.Value);
            }

            var randevular = await randevuSorgu.ToListAsync();

            int toplamHayvan = await _context.EvcilHayvanlar.CountAsync();

            DateTime bugun = DateTime.Today;
            DateTime otuzGunSinir = bugun.AddDays(31);

            var asilar = await _context.AsiKayitlari
                .AsNoTracking()
                .Include(a => a.EvcilHayvan)
                    .ThenInclude(h => h!.Sahip)
                .Where(a => a.SonrakiAsiTarihi != null && a.SonrakiAsiTarihi.Value < otuzGunSinir)
                .OrderBy(a => a.SonrakiAsiTarihi)
                .ToListAsync();

            var asiUyariListesi = asilar.Select(a =>
            {
                var sahip = a.EvcilHayvan?.Sahip;
                string sahipMetni = string.IsNullOrWhiteSpace(sahip?.KullaniciAdi)
                    ? (sahip?.Email ?? "-")
                    : $"{sahip.KullaniciAdi} {sahip.KullaniciSoyadi}";

                return new AsiUyariSatiri
                {
                    EvcilHayvanId = a.EvcilHayvanId,
                    HayvanAdi = a.EvcilHayvan?.Ad ?? "-",
                    Tur = a.EvcilHayvan?.Tur ?? "-",
                    SahipBilgisi = sahipMetni,
                    AsiAdi = a.AsiAdi,
                    SonrakiAsiTarihi = a.SonrakiAsiTarihi!.Value,
                    KalanGun = (a.SonrakiAsiTarihi!.Value.Date - bugun).Days
                };
            }).ToList();

            return new RaporViewModel
            {
                BaslangicTarihi = baslangicTarihi,
                BitisTarihi = bitisTarihi,
                SeciliKlinikId = klinikId,

                ToplamKlinik = klinikler.Count,
                ToplamVeteriner = filtreliKlinikler.Sum(k => k.Veterinerler.Count),
                ToplamHizmet = filtreliKlinikler.Sum(k => k.Hizmetler.Count),
                ToplamEvcilHayvan = toplamHayvan,

                ToplamRandevu = randevular.Count,
                BekleyenRandevu = randevular.Count(r => r.Durum == RandevuDurumu.Beklemede),
                OnaylananRandevu = randevular.Count(r => r.Durum == RandevuDurumu.Onaylandi),
                TamamlananRandevu = randevular.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                IptalEdilenRandevu = randevular.Count(r => r.Durum == RandevuDurumu.IptalEdildi),

                TamamlananCiro = randevular
                    .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                    .Sum(r => r.Ucret),
                BeklenenOnayliCiro = randevular
                    .Where(r => r.Durum == RandevuDurumu.Onaylandi)
                    .Sum(r => r.Ucret),

                HizmetRaporu = randevular
                    .GroupBy(r => new
                    {
                        r.HizmetId,
                        HizmetAdi = r.Hizmet?.HizmetAdi ?? "Bilinmeyen Hizmet",
                        KlinikAdi = r.Veteriner?.Klinik?.KlinikAdi ?? "-"
                    })
                    .Select(g => new HizmetRaporSatiri
                    {
                        HizmetAdi = g.Key.HizmetAdi,
                        KlinikAdi = g.Key.KlinikAdi,
                        RandevuSayisi = g.Count(),
                        TamamlananSayisi = g.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                        TamamlananCiro = g.Where(r => r.Durum == RandevuDurumu.Tamamlandi).Sum(r => r.Ucret)
                    })
                    .OrderByDescending(x => x.RandevuSayisi)
                    .ThenByDescending(x => x.TamamlananCiro)
                    .ToList(),

                VeterinerRaporu = randevular
                    .GroupBy(r => new
                    {
                        r.VeterinerId,
                        AdSoyad = r.Veteriner?.AdSoyad ?? "Bilinmeyen Hekim",
                        Uzmanlik = r.Veteriner?.UzmanlikAlani ?? "-",
                        KlinikAdi = r.Veteriner?.Klinik?.KlinikAdi ?? "-"
                    })
                    .Select(g => new VeterinerRaporSatiri
                    {
                        AdSoyad = g.Key.AdSoyad,
                        UzmanlikAlani = g.Key.Uzmanlik,
                        KlinikAdi = g.Key.KlinikAdi,
                        ToplamRandevu = g.Count(),
                        TamamlananRandevu = g.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                        IptalEdilenRandevu = g.Count(r => r.Durum == RandevuDurumu.IptalEdildi),
                        TamamlananCiro = g.Where(r => r.Durum == RandevuDurumu.Tamamlandi).Sum(r => r.Ucret)
                    })
                    .OrderByDescending(x => x.TamamlananRandevu)
                    .ThenByDescending(x => x.ToplamRandevu)
                    .ToList(),

                KlinikRaporu = filtreliKlinikler
                    .Select(k =>
                    {
                        var klinikRandevulari = randevular
                            .Where(r => r.Veteriner != null && r.Veteriner.KlinikId == k.KlinikId)
                            .ToList();

                        return new KlinikRaporSatiri
                        {
                            KlinikId = k.KlinikId,
                            KlinikAdi = k.KlinikAdi,
                            VeterinerSayisi = k.Veterinerler.Count,
                            HizmetSayisi = k.Hizmetler.Count,
                            RandevuSayisi = klinikRandevulari.Count,
                            TamamlananCiro = klinikRandevulari
                                .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                                .Sum(r => r.Ucret)
                        };
                    })
                    .OrderByDescending(x => x.TamamlananCiro)
                    .ThenByDescending(x => x.RandevuSayisi)
                    .ToList(),

                GecikenAsilar = asiUyariListesi.Where(a => a.KalanGun < 0).ToList(),
                YaklasanAsilar = asiUyariListesi.Where(a => a.KalanGun >= 0).ToList()
            };
        }
    }
}