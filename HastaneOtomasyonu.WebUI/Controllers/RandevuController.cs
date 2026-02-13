using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.Entities.Concrete;
using Microsoft.AspNetCore.Authorization; // GÜVENLİK KÜTÜPHANESİ
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HastaneOtomasyonu.WebUI.Controllers
{
    [Authorize(Roles = "Admin")] // SADECE ADMİNLER GİREBİLİR
    public class RandevuController : Controller
    {
        private IRandevuService _randevuService;
        private IDoktorService _doktorService;
        private IHastaService _hastaService;

        private const int MuayeneSuresi = 20;

        public RandevuController(IRandevuService randevuService, IDoktorService doktorService, IHastaService hastaService)
        {
            _randevuService = randevuService;
            _doktorService = doktorService;
            _hastaService = hastaService;
        }

        public IActionResult Index()
        {
            var randevular = _randevuService.GetAll();
            return View(randevular);
        }

        [HttpGet]
        public IActionResult Add()
        {
            DropdownlariDoldur();
            return View();
        }

        [HttpPost]
        public IActionResult Add(Randevu randevu)
        {
            var doktorunRandevulari = _randevuService.GetAll()
                .Where(x => x.DoktorId == randevu.DoktorId && x.Tarih.Date == randevu.Tarih.Date)
                .ToList();

            bool cakismaVar = false;
            foreach (var mevcutRandevu in doktorunRandevulari)
            {
                var zamanFarki = Math.Abs((mevcutRandevu.Tarih - randevu.Tarih).TotalMinutes);
                if (zamanFarki < MuayeneSuresi)
                {
                    cakismaVar = true;
                    break;
                }
            }

            if (cakismaVar)
            {
                DropdownlariDoldur();
                ViewBag.Hata = $"⚠️ Randevu verilemedi! Doktorun bu saatte veya yakınında ({MuayeneSuresi} dk içinde) başka bir hastası var. Lütfen saati değiştiriniz.";
                return View(randevu);
            }

            _randevuService.Add(randevu);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var silinecek = _randevuService.GetById(id);
            if (silinecek != null)
            {
                _randevuService.Delete(silinecek);
            }
            return RedirectToAction("Index");
        }

        private void DropdownlariDoldur()
        {
            var doktorlar = _doktorService.GetAll()
                .Select(x => new { Id = x.DoktorId, AdSoyad = x.Ad + " " + x.Soyad + " (" + x.Brans + ")" }).ToList();

            var hastalar = _hastaService.GetAll()
                .Select(x => new { Id = x.HastaId, AdSoyad = x.Ad + " " + x.Soyad + " (TC: " + x.TcNo + ")" }).ToList();

            ViewBag.Doktorlar = new SelectList(doktorlar, "Id", "AdSoyad");
            ViewBag.Hastalar = new SelectList(hastalar, "Id", "AdSoyad");
        }
    }
}