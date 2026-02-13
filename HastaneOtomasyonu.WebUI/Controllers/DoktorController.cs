using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.Entities.Concrete;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HastaneOtomasyonu.WebUI.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class DoktorController : Controller
    {
        private IDoktorService _doktorService;
        private IPoliklinikService _poliklinikService;

        public DoktorController(IDoktorService doktorService, IPoliklinikService poliklinikService)
        {
            _doktorService = doktorService;
            _poliklinikService = poliklinikService;
        }

        public IActionResult Index()
        {
            var doktorlar = _doktorService.GetAll();
            return View(doktorlar);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Poliklinikler = new SelectList(_poliklinikService.GetAll(), "PoliklinikId", "PoliklinikAdi");
            return View();
        }

        [HttpPost]
        public IActionResult Add(Doktor doktor)
        {
            _doktorService.Add(doktor);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Poliklinikler = new SelectList(_poliklinikService.GetAll(), "PoliklinikId", "PoliklinikAdi");
            var doktor = _doktorService.GetById(id);
            return View(doktor);
        }

        [HttpPost]
        public IActionResult Edit(Doktor doktor)
        {
            _doktorService.Update(doktor);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var doktor = _doktorService.GetById(id);
            if (doktor != null)
            {
                _doktorService.Delete(doktor);
            }
            return RedirectToAction("Index");
        }
    }
}