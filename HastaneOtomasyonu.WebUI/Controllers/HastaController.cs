using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.Entities.Concrete;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;

namespace HastaneOtomasyonu.WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HastaController : Controller
    {
        private IHastaService _hastaService;

        public HastaController(IHastaService hastaService)
        {
            _hastaService = hastaService;
        }

        public IActionResult Index()
        {
            var hastalar = _hastaService.GetAll();
            return View(hastalar);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Hasta hasta)
        {
            _hastaService.Add(hasta);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var hasta = _hastaService.GetById(id);
            return View(hasta);
        }

        [HttpPost]
        public IActionResult Edit(Hasta hasta)
        {
            _hastaService.Update(hasta);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var hasta = _hastaService.GetById(id);
            if (hasta != null)
            {
                _hastaService.Delete(hasta);
            }
            return RedirectToAction("Index");
        }
    }
}