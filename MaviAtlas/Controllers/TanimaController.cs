using Microsoft.AspNetCore.Mvc;
using MaviAtlas.Data;

namespace MaviAtlas.Controllers;

public class TanimaController : Controller
{
    private readonly MaviAtlasContext _db;
    public TanimaController(MaviAtlasContext db)
    {
        _db = db;
    }
    public IActionResult Index()
    {
        ViewBag.Alanlar = _db.Turler.Select(t => t.YasamAlani).Distinct().ToList();
        ViewBag.Govdeler = _db.Turler.Select(t => t.Govde).Distinct().ToList();
        return View();
    }

    public IActionResult Sonuc(string? alan, string? govde)
    {
        var tumu = _db.Turler.ToList();
        bool alanSecili = !string.IsNullOrEmpty(alan);
        bool govdeSecili = !string.IsNullOrEmpty(govde);

        var sonuc = tumu
            .Where(t => (!alanSecili || t.YasamAlani == alan) && (!govdeSecili || t.Govde == govde))
            .ToList();

        bool tamEslesme = sonuc.Count > 0;

        if(!tamEslesme)
        {
            sonuc = tumu
                .Where(t => (alanSecili && t.YasamAlani == alan) || (govdeSecili && t.Govde == govde))
                .OrderByDescending(t => alanSecili && t.YasamAlani == alan)
                .Take(3)
                .ToList();
        }

        ViewBag.TamEslesme = tamEslesme;
        ViewBag.Alan = alanSecili ? alan: "fark etmez";
        ViewBag.Govde = govdeSecili ? govde : "fark etmez";
        return View(sonuc);
    }
}