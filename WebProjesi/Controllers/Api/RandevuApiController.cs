using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebProjesi.Models;
using WebProjesi.Services;

namespace WebProjesi.Controllers.Api
{
    [ApiController]
    [Route("api/randevular")]
    [IgnoreAntiforgeryToken]
    [Authorize(Roles = "Uye,Admin,Veteriner")]
    public class RandevuApiController : ControllerBase
    {
        private readonly IRandevuServisi _randevuServisi;
        private readonly UserManager<Kullanici> _userManager;

        public RandevuApiController(IRandevuServisi randevuServisi, UserManager<Kullanici> userManager)
        {
            _randevuServisi = randevuServisi;
            _userManager = userManager;
        }

        private string? AktifKullaniciId() => _userManager.GetUserId(User);

        private static RandevuDto DtoyaDonustur(Randevu r) => new(
            r.RandevuId,
            r.RandevuTarihi.ToString("yyyy-MM-dd HH:mm"),
            r.SureDakika,
            r.Ucret,
            r.Durum.ToString(),
            r.MuayeneNotu,
            r.EvcilHayvanId,
            r.EvcilHayvan?.Ad ?? string.Empty,
            r.EvcilHayvan?.Sahip?.Email,
            r.VeterinerId,
            r.Veteriner?.AdSoyad ?? string.Empty,
            r.Veteriner?.Klinik?.KlinikAdi,
            r.HizmetId,
            r.Hizmet?.HizmetAdi ?? string.Empty);

        [HttpGet]
        public async Task<IActionResult> GetRandevular(
            [FromQuery] RandevuDurumu? durum = null,
            [FromQuery] DateOnly? baslangic = null,
            [FromQuery] DateOnly? bitis = null)
        {
            string? sahipFiltresi = null;
            string? vetFiltresi = null;
            var aktifId = AktifKullaniciId();

            if (User.IsInRole("Veteriner") && !User.IsInRole("Admin"))
            {
                vetFiltresi = aktifId;
            }
            else if (User.IsInRole("Uye") && !User.IsInRole("Admin"))
            {
                sahipFiltresi = aktifId;
            }

            var liste = await _randevuServisi.RandevulariGetirAsync(sahipFiltresi, vetFiltresi, durum);

            if (baslangic.HasValue)
            {
                var basDt = baslangic.Value.ToDateTime(TimeOnly.MinValue);
                liste = liste.Where(r => r.RandevuTarihi >= basDt).ToList();
            }

            if (bitis.HasValue)
            {
                var bitDt = bitis.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                liste = liste.Where(r => r.RandevuTarihi < bitDt).ToList();
            }

            return Ok(liste.Select(DtoyaDonustur).ToList());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var randevu = await _randevuServisi.RandevuGetirByIdAsync(id);
            if (randevu == null)
            {
                return NotFound(new ApiMesajDto(false, "Randevu bulunamadı."));
            }

            var aktifId = AktifKullaniciId();
            bool yetkili = User.IsInRole("Admin") ||
                           (User.IsInRole("Veteriner") && randevu.Veteriner?.KullaniciId == aktifId) ||
                           (randevu.EvcilHayvan?.SahipId == aktifId);

            if (!yetkili)
            {
                return Forbid();
            }

            return Ok(DtoyaDonustur(randevu));
        }

        [HttpPost]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> Olustur([FromBody] RandevuOlusturApiRequest istek)
        {
            var randevu = new Randevu
            {
                EvcilHayvanId = istek.EvcilHayvanId,
                VeterinerId = istek.VeterinerId,
                HizmetId = istek.HizmetId,
                RandevuTarihi = istek.RandevuTarihi
            };

            string? aktifSahipId = User.IsInRole("Admin") ? null : AktifKullaniciId();
            var sonuc = await _randevuServisi.RandevuOlusturAsync(randevu, aktifSahipId);

            if (!sonuc.Basarili)
            {
                return BadRequest(new ApiMesajDto(false, sonuc.Mesaj));
            }

            return CreatedAtAction(nameof(GetById), new { id = randevu.RandevuId }, new
            {
                basarili = true,
                mesaj = sonuc.Mesaj,
                randevuId = randevu.RandevuId
            });
        }

        [HttpPatch("{id:int}/durum")]
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> DurumGuncelle(int id, [FromBody] RandevuDurumGuncelleApiRequest istek)
        {
            var randevu = await _randevuServisi.RandevuGetirByIdAsync(id);
            if (randevu == null)
            {
                return NotFound(new ApiMesajDto(false, "Randevu bulunamadı."));
            }

            if (!User.IsInRole("Admin") && randevu.Veteriner?.KullaniciId != AktifKullaniciId())
            {
                return Forbid();
            }

            var sonuc = await _randevuServisi.DurumGuncelleAsync(id, istek.YeniDurum);
            if (!sonuc.Basarili)
            {
                return BadRequest(new ApiMesajDto(false, sonuc.Mesaj));
            }

            return Ok(new ApiMesajDto(true, sonuc.Mesaj));
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Sil(int id)
        {
            var sonuc = await _randevuServisi.RandevuSilAsync(id);
            if (!sonuc.Basarili)
            {
                return NotFound(new ApiMesajDto(false, sonuc.Mesaj));
            }

            return Ok(new ApiMesajDto(true, sonuc.Mesaj));
        }
    }
}