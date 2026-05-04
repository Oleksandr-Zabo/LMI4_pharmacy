using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pharmacy.Data;
using pharmacy.Models;
using System.Diagnostics;

namespace pharmacy.Controllers
{
    public class HomeController : Controller
    {
        private readonly PharmacyDbContext _db;

        public HomeController(PharmacyDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RecreateDatabase()
        {
            DbInitializer.PrepareDatabase(_db);
            TempData["Success"] = "Базу даних пересоздано та заповнено даними.";
            return RedirectToAction(nameof(Index));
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
