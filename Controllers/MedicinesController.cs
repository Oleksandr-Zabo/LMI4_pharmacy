using Microsoft.AspNetCore.Mvc;
using pharmacy.Models;
using pharmacy.Services;
using System.Globalization;

namespace pharmacy.Controllers;

public class MedicinesController : Controller
{
    private readonly IMedicineStore _medicineStore;

    public MedicinesController(IMedicineStore medicineStore)
    {
        _medicineStore = medicineStore;
    }

    [HttpGet]
    public IActionResult Index(string? search)
    {
        var medicines = _medicineStore.GetAll().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            medicines = medicines.Where(x => x.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (x.Description ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        ViewBag.Search = search;
        return View(medicines.ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(MedicineItem medicine)
    {
        var priceRaw = Request.Form["UnitPrice"].ToString();
        var expiryRaw = Request.Form["ExpiryDate"].ToString();

        ModelState.Remove("UnitPrice");
        ModelState.Remove("ExpiryDate");

        if (string.IsNullOrWhiteSpace(priceRaw))
        {
            ModelState.AddModelError("UnitPrice", "Вкажіть ціну");
        }
        else if (!TryParseDecimal(priceRaw, out var parsedPrice))
        {
            ModelState.AddModelError("UnitPrice", "Некоректний формат ціни");
        }
        else if (parsedPrice <= 0)
        {
            ModelState.AddModelError("UnitPrice", "Ціна має бути більшою за 0");
        }
        else
        {
            medicine.UnitPrice = parsedPrice;
        }

        if (string.IsNullOrWhiteSpace(expiryRaw))
        {
            ModelState.AddModelError("ExpiryDate", "Вкажіть термін придатності");
        }
        else if (!DateTime.TryParse(expiryRaw, CultureInfo.CurrentCulture, DateTimeStyles.None, out var parsedDate)
            && !DateTime.TryParseExact(expiryRaw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
        {
            ModelState.AddModelError("ExpiryDate", "Некоректний формат дати");
        }
        else if (parsedDate.Date < DateTime.Today)
        {
            ModelState.AddModelError("ExpiryDate", "Неможливо додати прострочені ліки (дата має бути не раніше сьогодні)");
        }
        else
        {
            medicine.ExpiryDate = parsedDate.Date;
        }

        if (!ModelState.IsValid)
        {
            var medicines = _medicineStore.GetAll();
            ViewBag.Search = string.Empty;
            return View("Index", medicines);
        }

        _medicineStore.Add(medicine);
        TempData["Success"] = "Нові ліки додано.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Expired()
    {
        var medicines = _medicineStore.GetExpired();
        return View(medicines);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteExpired(int id)
    {
        if (_medicineStore.DeleteExpiredById(id))
        {
            TempData["Success"] = "Прострочені ліки видалено.";
        }
        else
        {
            TempData["Error"] = "Позицію не знайдено або вона не є простроченою.";
        }

        return RedirectToAction(nameof(Expired));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteAllExpired()
    {
        var deletedCount = _medicineStore.DeleteAllExpired();
        TempData["Success"] = deletedCount > 0
            ? $"Видалено прострочених позицій: {deletedCount}."
            : "Прострочених позицій для видалення немає.";

        return RedirectToAction(nameof(Expired));
    }

    private static bool TryParseDecimal(string raw, out decimal value)
    {
        var normalized = raw.Trim().Replace(" ", string.Empty);
        return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
            || decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value)
            || decimal.TryParse(normalized.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out value)
            || decimal.TryParse(normalized.Replace('.', ','), NumberStyles.Number, CultureInfo.GetCultureInfo("uk-UA"), out value);
    }
}
