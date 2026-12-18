using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProjesi.Services;

namespace WebProjesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RaporController : Controller
    {
        private readonly IRaporServisi _raporServisi;
        private readonly IKlinikServisi _klinikServisi;

        public RaporController(IRaporServisi raporServisi, IKlinikServisi klinikServisi)
        {
            _raporServisi = raporServisi;
            _klinikServisi = klinikServisi;
        }

        [HttpGet]
        public async Task<IActionResult> Index(DateOnly? baslangicTarihi = null, DateOnly? bitisTarihi = null, int? klinikId = null)
        {
            DateOnly bugun = DateOnly.FromDateTime(DateTime.Today);
            DateOnly baslangic = baslangicTarihi ?? bugun.AddMonths(-1);
            DateOnly bitis = bitisTarihi ?? bugun.AddMonths(1);

            if (bitis < baslangic)
            {
                (baslangic, bitis) = (bitis, baslangic);
            }

            var klinikler = await _klinikServisi.GetKliniklerAsync();
            ViewBag.Klinikler = new SelectList(klinikler.OrderBy(k => k.KlinikAdi), "KlinikId", "KlinikAdi", klinikId);

            var rapor = await _raporServisi.RaporGetirAsync(baslangic, bitis, klinikId);
            return View(rapor);
        }
    }
}