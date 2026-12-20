using System.Diagnostics;
using MaviAtlas.Data;
using MaviAtlas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaviAtlas.Controllers
{
    public class HomeController : Controller
    {
        private readonly MaviAtlasContext _db;

        public HomeController(MaviAtlasContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var duyurular = _db.Duyurular
                .AsNoTracking()
                .OrderByDescending(d => d.OlusturulmaUnixMilli)
                .ToList();

            return View(duyurular);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}