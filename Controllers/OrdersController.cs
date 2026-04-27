using Microsoft.AspNetCore.Mvc;
using pharmacy.Models;
using pharmacy.Services;
using System.Text.RegularExpressions;

namespace pharmacy.Controllers;

public class OrdersController : Controller
{
    private readonly IOrderStore _orderStore;
    private readonly IMedicineStore _medicineStore;

    public OrdersController(IOrderStore orderStore, IMedicineStore medicineStore)
    {
        _orderStore = orderStore;
        _medicineStore = medicineStore;
    }

    [HttpGet]
    public IActionResult Index(string? medicineCatalogSearch)
    {
        var model = BuildCreateOrderViewModel(medicineCatalogSearch);
        return View(model);
    }

    [HttpGet]
    public IActionResult Pickup(string? customerNameFilter, string? customerPhoneFilter)
    {
        var allOrders = _orderStore.GetAll().AsEnumerable();
        var orders = allOrders;

        if (!string.IsNullOrWhiteSpace(customerNameFilter))
        {
            orders = orders.Where(x => MatchesWildcardPattern(x.CustomerName, customerNameFilter));
        }

        if (!string.IsNullOrWhiteSpace(customerPhoneFilter))
        {
            orders = orders.Where(x => MatchesWildcardPattern(x.CustomerPhone, customerPhoneFilter));
        }

        var model = new PickupOrdersViewModel
        {
            Orders = orders.ToList(),
            PickedUpOrders = allOrders.Where(x => x.Status == OrderStatus.PickedUp).ToList(),
            CustomerNameFilter = customerNameFilter,
            CustomerPhoneFilter = customerPhoneFilter
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateOrderViewModel model)
    {
        var unitPriceKeys = ModelState.Keys
            .Where(k => k.Contains(".UnitPrice", StringComparison.OrdinalIgnoreCase))
            .ToList();
        foreach (var key in unitPriceKeys)
        {
            ModelState.Remove(key);
        }

        var activeMedicines = _medicineStore.GetAll()
            .Where(x =>
                x.ExpiryDate.HasValue &&
                x.ExpiryDate.Value.Date >= DateTime.Today &&
                x.Quantity > 0 &&
                x.UnitPrice.HasValue &&
                x.UnitPrice.Value > 0)
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        var requestedItems = model.NewOrder.Items
            .Where(x => !string.IsNullOrWhiteSpace(x.MedicineName) && x.Quantity > 0)
            .ToList();

        var normalizedItems = requestedItems
            .GroupBy(x => x.MedicineName.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => new PharmacyOrderItem
            {
                MedicineName = g.First().MedicineName.Trim(),
                Quantity = g.Sum(x => x.Quantity)
            })
            .ToList();

        if (normalizedItems.Count == 0)
        {
            ModelState.AddModelError("NewOrder.Items", "Додайте хоча б один препарат до замовлення.");
        }

        foreach (var item in normalizedItems)
        {
            if (!activeMedicines.TryGetValue(item.MedicineName, out var medicine))
            {
                ModelState.AddModelError("NewOrder.Items", $"Препарат '{item.MedicineName}' недоступний або прострочений.");
                continue;
            }

            if (item.Quantity > medicine.Quantity)
            {
                ModelState.AddModelError("NewOrder.Items", $"Для '{medicine.Name}' доступно лише {medicine.Quantity} шт.");
            }

            item.UnitPrice = medicine.UnitPrice!.Value;
        }

        model.NewOrder.Items = normalizedItems;

        if (!ModelState.IsValid)
        {
            var retryModel = BuildCreateOrderViewModel(model.MedicineCatalogSearch, model.NewOrder);
            return View("Index", retryModel);
        }

        model.NewOrder.OrderedAt = DateTime.Now;
        model.NewOrder.Status = OrderStatus.Ordered;
        _orderStore.Add(model.NewOrder);
        TempData["Success"] = "Замовлення створено.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PickUp(int id)
    {
        if (_orderStore.MarkPickedUp(id))
        {
            TempData["Success"] = "Замовлення видано клієнту.";
        }
        else
        {
            TempData["Error"] = "Неможливо виконати видачу для вибраного замовлення.";
        }

        return RedirectToAction(nameof(Pickup));
    }

    private CreateOrderViewModel BuildCreateOrderViewModel(string? medicineCatalogSearch, PharmacyOrder? newOrder = null)
    {
        var medicines = _medicineStore.GetAll()
            .Where(x =>
                x.ExpiryDate.HasValue &&
                x.ExpiryDate.Value.Date >= DateTime.Today &&
                x.Quantity > 0 &&
                x.UnitPrice.HasValue &&
                x.UnitPrice.Value > 0)
            .AsEnumerable();

        if (!string.IsNullOrWhiteSpace(medicineCatalogSearch))
        {
            medicines = medicines.Where(x => x.Name.Contains(medicineCatalogSearch, StringComparison.OrdinalIgnoreCase)
                || (x.Description ?? string.Empty).Contains(medicineCatalogSearch, StringComparison.OrdinalIgnoreCase));
        }

        return new CreateOrderViewModel
        {
            MedicineCatalogSearch = medicineCatalogSearch,
            AvailableMedicines = medicines.ToList(),
            RecentOrders = _orderStore.GetAll().Take(8).ToList(),
            NewOrder = newOrder ?? new PharmacyOrder
            {
                OrderedAt = DateTime.Now,
                Status = OrderStatus.Ordered
            }
        };
    }

    private static bool MatchesWildcardPattern(string source, string pattern)
    {
        var normalizedSource = source?.Trim() ?? string.Empty;
        var normalizedPattern = pattern?.Trim() ?? string.Empty;
        if (normalizedPattern.Length == 0)
        {
            return true;
        }

        if (!normalizedPattern.Contains('*') && !normalizedPattern.Contains('!'))
        {
            return normalizedSource.Contains(normalizedPattern, StringComparison.OrdinalIgnoreCase);
        }

        var regexPattern = Regex.Escape(normalizedPattern)
            .Replace("\\*", ".*")
            .Replace("\\!", ".");

        return Regex.IsMatch(normalizedSource, regexPattern, RegexOptions.IgnoreCase);
    }
}
