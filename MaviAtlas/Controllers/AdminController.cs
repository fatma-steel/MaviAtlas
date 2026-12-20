using MaviAtlas.Data;
using MaviAtlas.Models;
using Microsoft.AspNetCore.Mvc;

namespace MaviAtlas.Controllers
{
    public class AdminController : Controller
    {
        private const string AdminCookieName = "MaviAtlasIsAdmin";
        private const string AdminKullanici = "admin";
        private const string AdminSifre = "1234";

        private readonly MaviAtlasContext _db;

        public AdminController(MaviAtlasContext db)
        {
            _db = db;
        }

        private bool IsAdmin() => Request.Cookies[AdminCookieName] == "true";

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.IsAdmin = IsAdmin();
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

        [HttpGet]
        public IActionResult Ekle()
        {
            if (!IsAdmin())
                return RedirectToAction(nameof(Index));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(string duyuruTuru, string baslik, string icerik)
        {
            if (!IsAdmin())
                return RedirectToAction(nameof(Index));

            duyuruTuru = (duyuruTuru ?? "").Trim();
            baslik = (baslik ?? "").Trim();
            icerik = (icerik ?? "").Trim();

            if (duyuruTuru != "canli" && duyuruTuru != "genel")
            {
                ViewBag.Hata = "Geçerli bir duyuru türü seçin.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(baslik) || string.IsNullOrWhiteSpace(icerik))
            {
                ViewBag.Hata = "Başlık ve içerik alanları boş bırakılamaz.";
                return View();
            }

            var yeniDuyuru = new Duyuru
            {
                DuyuruTuru = duyuruTuru,
                Baslik = baslik.Length > 120 ? baslik[..120] : baslik,
                Icerik = icerik.Length > 1000 ? icerik[..1000] : icerik,
                OlusturulmaUnixMilli = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            _db.Duyurular.Add(yeniDuyuru);
            _db.SaveChanges();

            TempData["DuyuruBasari"] = "Duyuru eklendi.";
            return RedirectToAction(nameof(Ekle));
        }
    }
}