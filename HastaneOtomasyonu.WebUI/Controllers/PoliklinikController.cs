using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.Entities.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HastaneOtomasyonu.WebUI.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class PoliklinikController : Controller
    {
        private IPoliklinikService _poliklinikService;

        public PoliklinikController(IPoliklinikService poliklinikService)
        {
            _poliklinikService = poliklinikService;
        }

        public IActionResult Index()
        {
            var poliklinikler = _poliklinikService.GetAll();
            return View(poliklinikler);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Poliklinik poliklinik)
        {
            _poliklinikService.Add(poliklinik);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var poliklinik = _poliklinikService.GetById(id);
            return View(poliklinik);
        }

        [HttpPost]
        public IActionResult Edit(Poliklinik poliklinik)
        {
            _poliklinikService.Update(poliklinik);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var poliklinik = _poliklinikService.GetById(id);
            if (poliklinik != null)
            {
                _poliklinikService.Delete(poliklinik);
            }
            return RedirectToAction("Index");
        }
    }
}