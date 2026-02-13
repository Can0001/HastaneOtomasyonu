using HastaneOtomasyonu.Business.Abstract;
using Microsoft.AspNetCore.Authorization
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HastaneOtomasyonu.WebUI.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class HomeController : Controller
    {
        private IDoktorService _doktorService;
        private IPoliklinikService _poliklinikService;
        private IHastaService _hastaService;
        private IRandevuService _randevuService;

        public HomeController(IDoktorService doktorService, IPoliklinikService poliklinikService, IHastaService hastaService, IRandevuService randevuService)
        {
            _doktorService = doktorService;
            _poliklinikService = poliklinikService;
            _hastaService = hastaService;
            _randevuService = randevuService;
        }

        public IActionResult Index()
        {
            // Kart Sayıları
            ViewBag.DoktorSayisi = _doktorService.GetAll().Count;
            ViewBag.PoliklinikSayisi = _poliklinikService.GetAll().Count;
            ViewBag.HastaSayisi = _hastaService.GetAll().Count;
            ViewBag.RandevuSayisi = _randevuService.GetAll().Count;

            // Grafik Verileri
            var poliklinikler = _poliklinikService.GetAll();
            var doktorlar = _doktorService.GetAll();

            var grafikVerisi = poliklinikler.Select(p => new {
                Baslik = p.PoliklinikAdi,
                Sayi = doktorlar.Count(d => d.PoliklinikId == p.PoliklinikId)
            }).ToList();

            ViewBag.GrafikBasliklari = JsonSerializer.Serialize(grafikVerisi.Select(x => x.Baslik));
            ViewBag.GrafikSayilari = JsonSerializer.Serialize(grafikVerisi.Select(x => x.Sayi));

            return View();
        }
    }
}