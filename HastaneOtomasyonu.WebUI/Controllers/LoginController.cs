using HastaneOtomasyonu.DataAccess.Concrete;
using HastaneOtomasyonu.DataAccess.Concrete.EntityFramework;
using HastaneOtomasyonu.Entities.Concrete;
using HastaneOtomasyonu.WebUI.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HastaneOtomasyonu.WebUI.Controllers
{
    public class LoginController : Controller
    {
        HastaneContext _context = new HastaneContext();

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(Kullanici p, bool beniHatirla)
        {
            string sifreliParola = HashHelper.CreateSHA256(p.Sifre);

            var bilgiler = _context.Kullanicilar.FirstOrDefault(x => x.KullaniciAdi == p.KullaniciAdi && x.Sifre == sifreliParola);

            if (bilgiler != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, bilgiler.KullaniciAdi),
                    new Claim(ClaimTypes.Role, bilgiler.Rol)
                };

                var useridentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                ClaimsPrincipal principal = new ClaimsPrincipal(useridentity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = beniHatirla,
                    ExpiresUtc = beniHatirla ? DateTimeOffset.UtcNow.AddDays(7) : (DateTimeOffset?)null
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }

        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }
    }
}