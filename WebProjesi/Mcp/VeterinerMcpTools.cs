using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Mcp
{
    [McpServerToolType]
    public class VeterinerMcpTools
    {
        private readonly IHizmetServisi _hizmetServisi;
        private readonly IVeterinerServisi _veterinerServisi;
        private readonly IEvcilHayvanServisi _evcilHayvanServisi;
        private readonly IRandevuServisi _randevuServisi;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private static readonly JsonSerializerOptions JsonAyar = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public VeterinerMcpTools(
            IHizmetServisi hizmetServisi,
            IVeterinerServisi veterinerServisi,
            IEvcilHayvanServisi evcilHayvanServisi,
            IRandevuServisi randevuServisi,
            IHttpContextAccessor httpContextAccessor)
        {
            _hizmetServisi = hizmetServisi;
            _veterinerServisi = veterinerServisi;
            _evcilHayvanServisi = evcilHayvanServisi;
            _randevuServisi = randevuServisi;
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? Kullanici => _httpContextAccessor.HttpContext?.User;
        private string? AktifKullaniciId => Kullanici?.FindFirstValue(ClaimTypes.NameIdentifier);
        private bool AdminVeyaVeterinerMi =>
            Kullanici?.IsInRole("Admin") == true || Kullanici?.IsInRole("Veteriner") == true;

        private static string JsonYaz(object veri) => JsonSerializer.Serialize(veri, JsonAyar);

        [McpServerTool(Name = "hizmetleri_listele")]
        [Description("Kliniklerde sunulan tüm veteriner hizmetlerini ID, klinik adı, süre (dakika) ve ücret bilgileriyle listeler.")]
        public async Task<string> HizmetleriListeleAsync(
            [Description("İsteğe bağlı arama kelimesi (ör. muayene, aşı, kısırlaştırma)")] string? arama = null)
        {
            var hizmetler = await _hizmetServisi.GetHizmetlerAsync();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                string terim = arama.Trim();
                hizmetler = hizmetler
                    .Where(h => h.HizmetAdi.Contains(terim, StringComparison.OrdinalIgnoreCase) ||
                                (h.Aciklama != null && h.Aciklama.Contains(terim, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            var sonuc = hizmetler.Select(h => new
            {
                h.HizmetId,
                h.HizmetAdi,
                KlinikAdi = h.Klinik?.KlinikAdi ?? string.Empty,
                SureDakika = h.HizmetSuresi,
                h.Ucret,
                h.Aciklama
            }).ToList();

            return JsonYaz(new { toplam = sonuc.Count, hizmetler = sonuc });
        }

        [McpServerTool(Name = "evcil_hayvanlarim")]
        [Description("Giriş yapan kullanıcının erişebildiği evcil hayvanları ID, ad, tür, ırk, doğum tarihi ve kilo bilgileriyle listeler.")]
        public async Task<string> EvcilHayvanlarimAsync()
        {
            string? sahipFiltresi = AdminVeyaVeterinerMi ? null : AktifKullaniciId;
            if (!AdminVeyaVeterinerMi && string.IsNullOrEmpty(sahipFiltresi))
            {
                return JsonYaz(new { basarili = false, mesaj = "Kullanıcı kimliği doğrulanamadı." });
            }

            var hayvanlar = await _evcilHayvanServisi.HayvanlariGetirAsync(sahipFiltresi);
            var sonuc = hayvanlar.Select(h => new
            {
                h.HayvanId,
                h.Ad,
                h.Tur,
                h.Irk,
                DogumTarihi = h.DogumTarihi?.ToString("yyyy-MM-dd"),
                h.Kilo
            }).ToList();

            return JsonYaz(new { toplam = sonuc.Count, evcilHayvanlar = sonuc });
        }

        [McpServerTool(Name = "uygun_saatler")]
        [Description("Belirli bir hizmet ve tarih (yyyy-MM-dd) için o gün boş olan veteriner hekimleri ve uygun randevu saatlerini listeler.")]
        public async Task<string> UygunSaatlerAsync(
            [Description("Hizmet ID (hizmetleri_listele aracından alınabilir)")] int hizmetId,
            [Description("Tarih (yyyy-MM-dd formatında, ör. 2026-12-21)")] string tarih)
        {
            if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenTarih))
            {
                return JsonYaz(new { basarili = false, mesaj = "Tarih yyyy-MM-dd formatında olmalıdır (ör. 2026-12-21)." });
            }

            var hizmet = await _hizmetServisi.GetHizmetByIdAsync(hizmetId);
            if (hizmet == null)
            {
                return JsonYaz(new { basarili = false, mesaj = $"Hizmet ID {hizmetId} bulunamadı." });
            }

            var tumVeterinerler = await _veterinerServisi.VeterinerleriGetirAsync();
            var uygunHekimler = tumVeterinerler
                .Where(v => v.KlinikId == hizmet.KlinikId && v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId))
                .ToList();

            if (!uygunHekimler.Any())
            {
                return JsonYaz(new
                {
                    basarili = false,
                    mesaj = $"{hizmet.HizmetAdi} hizmetini veren veteriner hekim bulunamadı."
                });
            }

            var hekimSaatleri = new List<object>();
            foreach (var vet in uygunHekimler)
            {
                var sonuc = await _randevuServisi.UygunSaatleriGetirAsync(vet.VeterinerId, hizmetId, secilenTarih);
                hekimSaatleri.Add(new
                {
                    vet.VeterinerId,
                    vet.AdSoyad,
                    vet.UzmanlikAlani,
                    KlinikAdi = vet.Klinik?.KlinikAdi ?? string.Empty,
                    Basarili = sonuc.Basarili,
                    Durum = sonuc.Mesaj,
                    UygunSaatler = sonuc.Saatler.Select(s => s.ToString("HH:mm")).ToList()
                });
            }

            return JsonYaz(new
            {
                basarili = true,
                hizmet = new { hizmet.HizmetId, hizmet.HizmetAdi, hizmet.HizmetSuresi, hizmet.Ucret },
                tarih = secilenTarih.ToString("yyyy-MM-dd"),
                hekimler = hekimSaatleri
            });
        }

        [McpServerTool(Name = "asi_takvimi")]
        [Description("Verilen evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını döner. Üye rolündeki kullanıcılar yalnızca kendi hayvanlarını görebilir.")]
        public async Task<string> AsiTakvimiAsync(
            [Description("Evcil hayvanın adı (ör. Pamuk)")] string hayvanAdi)
        {
            if (string.IsNullOrWhiteSpace(hayvanAdi))
            {
                return JsonYaz(new { basarili = false, mesaj = "Evcil hayvan adı zorunludur." });
            }

            string? sahipFiltresi = AdminVeyaVeterinerMi ? null : AktifKullaniciId;
            if (!AdminVeyaVeterinerMi && string.IsNullOrEmpty(sahipFiltresi))
            {
                return JsonYaz(new { basarili = false, mesaj = "Kullanıcı kimliği doğrulanamadı." });
            }

            var asilar = await _evcilHayvanServisi.AsiTakvimiGetirAsync(hayvanAdi, sahipFiltresi);
            if (!asilar.Any())
            {
                return JsonYaz(new
                {
                    basarili = true,
                    hayvanAdi,
                    mesaj = $"'{hayvanAdi}' için erişiminiz dahilinde kayıtlı aşı bulunamadı.",
                    asilar = Array.Empty<object>()
                });
            }

            var liste = asilar.Select(a =>
            {
                string durum = !a.SonrakiAsiTarihi.HasValue
                    ? "Tek doz / Belirtilmedi"
                    : a.SonrakiAsiTarihi.Value.Date < DateTime.Today
                        ? "Gecikti"
                        : a.SonrakiAsiTarihi.Value.Date <= DateTime.Today.AddDays(30)
                            ? "Yaklaşıyor"
                            : "Planlandı";

                return new
                {
                    a.AsiKaydiId,
                    HayvanAdi = a.EvcilHayvan?.Ad ?? hayvanAdi,
                    a.AsiAdi,
                    YapildigiTarih = a.AsiTarihi.ToString("yyyy-MM-dd"),
                    SonrakiDozTarihi = a.SonrakiAsiTarihi?.ToString("yyyy-MM-dd"),
                    Durum = durum
                };
            }).ToList();

            return JsonYaz(new
            {
                basarili = true,
                hayvanAdi,
                toplam = liste.Count,
                asilar = liste
            });
        }

        [McpServerTool(Name = "randevu_olustur")]
        [Description("Seçilen evcil hayvan, veteriner hekim, hizmet ve tarih-saat için 'Beklemede' durumunda randevu oluşturur. Çakışma veya uygunsuzluk varsa nedenini açıklar.")]
        public async Task<string> RandevuOlusturAsync(
            [Description("Evcil hayvan ID (evcil_hayvanlarim aracından alınabilir)")] int evcilHayvanId,
            [Description("Veteriner hekim ID (uygun_saatler aracından alınabilir)")] int veterinerId,
            [Description("Hizmet ID (hizmetleri_listele aracından alınabilir)")] int hizmetId,
            [Description("Randevu tarih ve saati (yyyy-MM-dd HH:mm formatında, ör. 2026-12-21 10:30)")] string tarihSaat)
        {
            if (Kullanici?.IsInRole("Admin") != true && Kullanici?.IsInRole("Uye") != true)
            {
                return JsonYaz(new { basarili = false, mesaj = "Yalnızca hayvan sahipleri veya yöneticiler randevu oluşturabilir." });
            }

            string[] formatlar = ["yyyy-MM-dd HH:mm", "yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss"];
            if (!DateTime.TryParseExact(tarihSaat.Trim(), formatlar, CultureInfo.InvariantCulture, DateTimeStyles.None, out var randevuTarihi))
            {
                return JsonYaz(new { basarili = false, mesaj = "tarihSaat 'yyyy-MM-dd HH:mm' formatında olmalıdır (ör. 2026-12-21 10:30)." });
            }

            var randevu = new Randevu
            {
                EvcilHayvanId = evcilHayvanId,
                VeterinerId = veterinerId,
                HizmetId = hizmetId,
                RandevuTarihi = randevuTarihi
            };

            string? aktifSahipId = Kullanici?.IsInRole("Admin") == true ? null : AktifKullaniciId;
            var sonuc = await _randevuServisi.RandevuOlusturAsync(randevu, aktifSahipId);

            if (!sonuc.Basarili)
            {
                return JsonYaz(new { basarili = false, mesaj = sonuc.Mesaj });
            }

            return JsonYaz(new
            {
                basarili = true,
                mesaj = sonuc.Mesaj,
                randevuId = randevu.RandevuId,
                durum = randevu.Durum.ToString(),
                sureDakika = randevu.SureDakika,
                ucret = randevu.Ucret
            });
        }
    }
}