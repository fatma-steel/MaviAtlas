using Microsoft.AspNetCore.Mvc;

namespace MaviAtlas.Controllers
{
    public class AdminController : Controller
    {
        private const string AdminCookieName = "MaviAtlasIsAdmin";
        private const string AdminKullanici = "admin";
        private const string AdminSifre = "1234";

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.IsAdmin = Request.Cookies[AdminCookieName] == "true";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Giris(string kullaniciAdi, string sifre)
        {
            kullaniciAdi = (kullaniciAdi ?? "").Trim();
            sifre = (sifre ?? "").Trim();

            if (kullaniciAdi == AdminKullanici && sifre == AdminSifre)
            {
                Response.Cookies.Append(AdminCookieName, "true", new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddDays(1),
                    HttpOnly = true,
                    IsEssential = true
                });

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
            ViewBag.IsAdmin = false;
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cikis()
        {
            Response.Cookies.Delete(AdminCookieName);
            return RedirectToAction(nameof(Index));
        }
    }
}