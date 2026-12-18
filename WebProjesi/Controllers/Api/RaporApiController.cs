using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProjesi.Services;

namespace WebProjesi.Controllers.Api
{
    [ApiController]
    [Route("api/raporlar")]
    [IgnoreAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class RaporApiController : ControllerBase
    {
        private readonly IRaporServisi _raporServisi;

        public RaporApiController(IRaporServisi raporServisi)
        {
            _raporServisi = raporServisi;
        }

        [HttpGet("ozet")]
        public async Task<IActionResult> GetOzet(
            [FromQuery] DateOnly? baslangicTarihi = null,
            [FromQuery] DateOnly? bitisTarihi = null,
            [FromQuery] int? klinikId = null)
        {
            DateOnly bugun = DateOnly.FromDateTime(DateTime.Today);
            DateOnly baslangic = baslangicTarihi ?? bugun.AddMonths(-1);
            DateOnly bitis = bitisTarihi ?? bugun.AddMonths(1);

            var rapor = await _raporServisi.RaporGetirAsync(baslangic, bitis, klinikId);
            return Ok(rapor);
        }
    }
}