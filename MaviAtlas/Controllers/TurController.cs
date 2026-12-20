using Microsoft.AspNetCore.Mvc;
using MaviAtlas.Data;
using MaviAtlas.Models;

namespace MaviAtlas.Controllers;

public class TurController : Controller
{
    private readonly MaviAtlasContext _db;
    public TurController(MaviAtlasContext db)
    {
        _db = db;
    }

    private string GetUserUuid()
    {
        return Request.Cookies["MaviAtlasUserId"]
            ?? HttpContext.Items["MaviAtlasUserId"]?.ToString()
            ?? "";
    }

    public IActionResult Index(string? grup)
    { 
        var sorgu = _db.Turler.AsQueryable();
        if (!string.IsNullOrEmpty(grup))
            sorgu = sorgu.Where(t => t.Grup == grup);

        ViewBag.Gruplar = _db.Turler.Select(t => t.Grup).Distinct().ToList();
        ViewBag.SeciliGrup = grup;
        return View(sorgu.ToList());
    }

    public IActionResult Detay(int id)
    {
        var tur = _db.Turler.FirstOrDefault(t => t.Id == id);
        if (tur == null) return NotFound();

        tur.Yorumlar = _db.Yorumlar
            .Where(y => y.TurId == id)
            .OrderByDescending(y => y.OlusturulmaUnixMilli)
            .Take(3)
            .ToList();

        ViewBag.CurrentUserUuid = GetUserUuid();
        return View(tur);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult YorumEkle(int turId, string kullaniciAdi, string icerik)
    {
        if (!_db.Turler.Any(t => t.Id == turId))
            return NotFound();

        kullaniciAdi = (kullaniciAdi ?? "").Trim();
        icerik = (icerik ?? "").Trim();

        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(icerik))
        {
            TempData["YorumHata"] = "Kullanıcı adı ve yorum alanları boş bırakılamaz.";
            return RedirectToAction(nameof(Detay), new { id = turId });
        }

        var yeniYorum = new Yorum
        {
            TurId = turId,
            KullaniciUuid = GetUserUuid(),
            KullaniciAdi = kullaniciAdi.Length > 50 ? kullaniciAdi[..50] : kullaniciAdi,
            Icerik = icerik.Length > 500 ? icerik[..500] : icerik,
            OlusturulmaUnixMilli = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        _db.Yorumlar.Add(yeniYorum);
        _db.SaveChanges();

        return RedirectToAction(nameof(Detay), new { id = turId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult YorumDuzenle(int id, string icerik)
    {
        var yorum = _db.Yorumlar.FirstOrDefault(y => y.Id == id);
        if (yorum == null) return NotFound();

        string currentUuid = GetUserUuid();
        if (string.IsNullOrEmpty(currentUuid) || yorum.KullaniciUuid != currentUuid)
            return Forbid();

        icerik = (icerik ?? "").Trim();
        if (string.IsNullOrWhiteSpace(icerik))
        {
            TempData["YorumHata"] = "Yorum içeriği boş bırakılamaz.";
            return RedirectToAction(nameof(Detay), new { id = yorum.TurId });
        }

        yorum.Icerik = icerik.Length > 500 ? icerik[..500] : icerik;
        _db.SaveChanges();

        return RedirectToAction(nameof(Detay), new { id = yorum.TurId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult YorumSil(int id)
    {
        var yorum = _db.Yorumlar.FirstOrDefault(y => y.Id == id);
        if (yorum == null) return NotFound();

        string currentUuid = GetUserUuid();
        if (string.IsNullOrEmpty(currentUuid) || yorum.KullaniciUuid != currentUuid)
            return Forbid();

        int turId = yorum.TurId;
        _db.Yorumlar.Remove(yorum);
        _db.SaveChanges();

        return RedirectToAction(nameof(Detay), new { id = turId });
    }

    public IActionResult Gruplar()
    {
        var gruplar = _db.Turler.AsEnumerable().GroupBy(t => t.Grup).OrderBy(g => g.Key).ToList();
        return View(gruplar);
    }

    [HttpPost]
    public IActionResult ToggleFavori(int id)
    {
        string favoriCookie = Request.Cookies["MaviAtlasFavoriler"] ?? "";
        var favoriler = favoriCookie.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

        string strId = id.ToString();
        bool isFavori = false;

        if (favoriler.Contains(strId))
        {
            favoriler.Remove(strId);
        }
        else
        {
            if (favoriler.Count >= 1)
            {
                if (int.TryParse(favoriler.First(), out int mevcutFavoriId))
                {
                    var mevcutCanli = _db.Turler.FirstOrDefault(t => t.Id == mevcutFavoriId);
                    if (mevcutCanli != null)
                    {
                        string mesaj = $"\"{mevcutCanli.TurkceAd}\" Canlısı Favori olarak belirlenmiş. Önce onu favorilerden çıkarmalısınız.";
                        return Json(new { basarili = false, isFavori = false, uyari = mesaj });
                    }
                }
                return Json(new { basarili = false, isFavori = false, uyari = "Zaten bir favori canlınız var!" });
            }

            favoriler.Add(strId);
            isFavori = true;
        }

        Response.Cookies.Append("MaviAtlasFavoriler", string.Join(",", favoriler), new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = true,
            IsEssential = true
        });

        return Json(new { basarili = true, isFavori = isFavori });
    }
}