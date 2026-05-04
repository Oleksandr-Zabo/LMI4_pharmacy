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
                || (x.Description ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase)
                || (x.Category ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase)
                || (x.ActiveIngredient ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        ViewBag.Search = search;
        return View(medicines.ToList());
    }

    [HttpGet]
    public IActionResult Photo(int id)
    {
        var medicine = _medicineStore.GetAll().FirstOrDefault(x => x.Id == id);
        if (medicine?.HasPhoto != true)
        {
            return NotFound();
        }

        return File(medicine.PhotoData!, medicine.PhotoContentType ?? "image/jpeg");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MedicineItem medicine, IFormFile? photo)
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

        if (photo is not null && photo.Length > 0)
        {
            using var memory = new MemoryStream();
            await photo.CopyToAsync(memory);
            medicine.PhotoData = memory.ToArray();
            medicine.PhotoContentType = string.IsNullOrWhiteSpace(photo.ContentType) ? "image/jpeg" : photo.ContentType;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (_medicineStore.DeleteById(id))
        {
            TempData["Success"] = "Ліки видалено.";
        }
        else
        {
            TempData["Error"] = "Ліки не знайдено.";
        }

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
