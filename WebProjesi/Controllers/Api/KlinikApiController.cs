using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Controllers.Api
{
    [ApiController]
    [Route("api")]
    [IgnoreAntiforgeryToken]
    public class KlinikApiController : ControllerBase
    {
        private readonly IKlinikServisi _klinikServisi;
        private readonly IHizmetServisi _hizmetServisi;
        private readonly IVeterinerServisi _veterinerServisi;
        private readonly IRandevuServisi _randevuServisi;
        private readonly IEvcilHayvanServisi _evcilHayvanServisi;
        private readonly UserManager<Kullanici> _userManager;

        public KlinikApiController(
            IKlinikServisi klinikServisi,
            IHizmetServisi hizmetServisi,
            IVeterinerServisi veterinerServisi,
            IRandevuServisi randevuServisi,
            IEvcilHayvanServisi evcilHayvanServisi,
            UserManager<Kullanici> userManager)
        {
            _klinikServisi = klinikServisi;
            _hizmetServisi = hizmetServisi;
            _veterinerServisi = veterinerServisi;
            _randevuServisi = randevuServisi;
            _evcilHayvanServisi = evcilHayvanServisi;
            _userManager = userManager;
        }

        [HttpGet("klinikler")]
        public async Task<IActionResult> GetKlinikler([FromQuery] string? arama = null)
        {
            var klinikler = await _klinikServisi.GetKliniklerAsync();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                string terim = arama.Trim();
                klinikler = klinikler
                    .Where(k => k.KlinikAdi.Contains(terim, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var sonuc = klinikler.Select(k => new KlinikDto(
                k.KlinikId,
                k.KlinikAdi,
                k.AcilisSaati?.ToString("HH:mm"),
                k.KapanisSaati?.ToString("HH:mm"))).ToList();

            return Ok(sonuc);
        }

        [HttpGet("klinikler/{id:int}")]
        public async Task<IActionResult> GetKlinikDetay(int id)
        {
            var klinik = await _klinikServisi.GetKlinikDetayAsync(id);
            if (klinik == null)
            {
                return NotFound(new ApiMesajDto(false, "Klinik bulunamadı."));
            }

            var dto = new KlinikDetayDto(
                klinik.KlinikId,
                klinik.KlinikAdi,
                klinik.AcilisSaati?.ToString("HH:mm"),
                klinik.KapanisSaati?.ToString("HH:mm"),
                klinik.Hizmetler.Select(h => new HizmetDto(
                    h.HizmetId,
                    h.HizmetAdi,
                    h.Aciklama,
                    h.HizmetSuresi,
                    h.Ucret,
                    h.KlinikId,
                    klinik.KlinikAdi)).ToList(),
                klinik.Veterinerler.Select(v => new VeterinerOzetDto(
                    v.VeterinerId,
                    v.AdSoyad,
                    v.UzmanlikAlani)).ToList());

            return Ok(dto);
        }

        [HttpGet("hizmetler")]
        public async Task<IActionResult> GetHizmetler([FromQuery] int? klinikId = null, [FromQuery] string? arama = null)
        {
            var hizmetler = await _hizmetServisi.GetHizmetlerAsync();

            if (klinikId.HasValue)
            {
                hizmetler = hizmetler.Where(h => h.KlinikId == klinikId.Value).ToList();
            }

            if (!string.IsNullOrWhiteSpace(arama))
            {
                string terim = arama.Trim();
                hizmetler = hizmetler
                    .Where(h => h.HizmetAdi.Contains(terim, StringComparison.OrdinalIgnoreCase) ||
                                (h.Aciklama != null && h.Aciklama.Contains(terim, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            var sonuc = hizmetler.Select(h => new HizmetDto(
                h.HizmetId,
                h.HizmetAdi,
                h.Aciklama,
                h.HizmetSuresi,
                h.Ucret,
                h.KlinikId,
                h.Klinik?.KlinikAdi ?? string.Empty)).ToList();

            return Ok(sonuc);
        }

        [HttpGet("veterinerler")]
        public async Task<IActionResult> GetVeterinerler(
            [FromQuery] int? klinikId = null,
            [FromQuery] string? uzmanlik = null,
            [FromQuery] int? hizmetId = null)
        {
            var trKultur = new CultureInfo("tr-TR");
            var veterinerler = await _veterinerServisi.VeterinerleriGetirAsync();

            if (klinikId.HasValue)
            {
                veterinerler = veterinerler.Where(v => v.KlinikId == klinikId.Value).ToList();
            }

            if (!string.IsNullOrWhiteSpace(uzmanlik))
            {
                string terim = uzmanlik.Trim();
                veterinerler = veterinerler
                    .Where(v => v.UzmanlikAlani.Contains(terim, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (hizmetId.HasValue)
            {
                veterinerler = veterinerler
                    .Where(v => v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId.Value))
                    .ToList();
            }

            var sonuc = veterinerler.Select(v => new VeterinerDto(
                v.VeterinerId,
                v.AdSoyad,
                v.UzmanlikAlani,
                v.KlinikId,
                v.Klinik?.KlinikAdi ?? string.Empty,
                v.VeterinerHizmetler
                    .Where(vh => vh.Hizmet != null)
                    .Select(vh => vh.Hizmet!.HizmetAdi)
                    .ToList(),
                v.MusaitlikDurumlari
                    .OrderBy(m => m.Gun == DayOfWeek.Sunday ? 7 : (int)m.Gun)
                    .ThenBy(m => m.BaslangicSaati)
                    .Select(m => new MusaitlikDto(
                        trKultur.DateTimeFormat.GetDayName(m.Gun),
                        m.BaslangicSaati?.ToString("HH:mm"),
                        m.BitisSaati?.ToString("HH:mm")))
                    .ToList())).ToList();

            return Ok(sonuc);
        }

        [HttpGet("veterinerler/{id:int}/uygun-saatler")]
        public async Task<IActionResult> GetUygunSaatler(int id, [FromQuery] int hizmetId, [FromQuery] string tarih)
        {
            if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenTarih))
            {
                return BadRequest(new ApiMesajDto(false, "Tarih yyyy-MM-dd formatında olmalıdır."));
            }

            var sonuc = await _randevuServisi.UygunSaatleriGetirAsync(id, hizmetId, secilenTarih);
            if (!sonuc.Basarili)
            {
                return BadRequest(new ApiMesajDto(false, sonuc.Mesaj));
            }

            return Ok(new
            {
                basarili = true,
                mesaj = sonuc.Mesaj,
                saatler = sonuc.Saatler.Select(s => s.ToString("HH:mm")).ToList()
            });
        }

        [HttpGet("asi-takvimi")]
        [Authorize(Roles = "Uye,Admin,Veteriner")]
        public async Task<IActionResult> GetAsiTakvimi([FromQuery] string hayvanAdi)
        {
            if (string.IsNullOrWhiteSpace(hayvanAdi))
            {
                return BadRequest(new ApiMesajDto(false, "hayvanAdi parametresi zorunludur."));
            }

            string? sahipFiltresi = (User.IsInRole("Admin") || User.IsInRole("Veteriner"))
                ? null
                : _userManager.GetUserId(User);

            var asilar = await _evcilHayvanServisi.AsiTakvimiGetirAsync(hayvanAdi, sahipFiltresi);

            var sonuc = asilar.Select(a =>
            {
                string durum;
                if (!a.SonrakiAsiTarihi.HasValue)
                    durum = "Tek doz / Belirtilmedi";
                else if (a.SonrakiAsiTarihi.Value.Date < DateTime.Today)
                    durum = "Gecikti";
                else if (a.SonrakiAsiTarihi.Value.Date <= DateTime.Today.AddDays(30))
                    durum = "Yaklaşıyor";
                else
                    durum = "Planlandı";

                return new AsiKaydiDto(
                    a.AsiKaydiId,
                    a.EvcilHayvan?.Ad ?? hayvanAdi,
                    a.AsiAdi,
                    a.AsiTarihi.ToString("yyyy-MM-dd"),
                    a.SonrakiAsiTarihi?.ToString("yyyy-MM-dd"),
                    durum);
            }).ToList();

            return Ok(sonuc);
        }
    }
}