using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pharmacy.Data;
using pharmacy.Models;
using pharmacy.Services;
using System.Globalization;
using System.Text.RegularExpressions;

namespace pharmacy.Controllers;

public class OrdersController : Controller
{
    private readonly IOrderStore _orderStore;
    private readonly IMedicineStore _medicineStore;
    private readonly PharmacyDbContext _db;
    private readonly UkrainianTextNormalizer _textNormalizer;

    private static readonly string[] QuantityWords =
    [
        "один", "одну", "одна", "два", "дві", "три", "чотири", "п'ять", "п’ять", "шість", "сім", "вісім", "дев'ять", "десять"
    ];

    private static readonly string[] QuantitySuffixes =
    [
        "шт", "штук", "таблеток", "табл", "капсул", "капсули", "пачок", "упаковок", "пакетів"
    ];

    public OrdersController(IOrderStore orderStore, IMedicineStore medicineStore, PharmacyDbContext db, UkrainianTextNormalizer textNormalizer)
    {
        _orderStore = orderStore;
        _medicineStore = medicineStore;
        _db = db;
        _textNormalizer = textNormalizer;
    }

    [HttpGet]
    public IActionResult Index(string? medicineCatalogSearch)
    {
        var model = BuildCreateOrderViewModel(medicineCatalogSearch);
        return View(model);
    }

    [HttpGet]
    public IActionResult Voice(string? text)
    {
        var model = BuildVoiceOrderViewModel(text);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult VoiceSearch(string recognizedText)
    {
        return RedirectToAction(nameof(Voice), new { text = recognizedText });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult VoiceMedicineSearch(string recognizedText)
    {
        return RedirectToAction(nameof(Voice), new { text = recognizedText });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateRecommendedVoiceOrder(string recognizedText)
    {
        var model = BuildVoiceOrderViewModel(recognizedText);
        var items = model.RecommendedOrderItems.ToList();

        if (items.Count == 0)
        {
            model.MedicineOrderError = "Не вдалося сформувати рекомендоване замовлення.";
            return View(nameof(Voice), model);
        }

        var allMedicines = _medicineStore.GetAll()
            .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value.Date >= DateTime.Today && x.Quantity > 0 && x.UnitPrice.HasValue && x.UnitPrice.Value > 0)
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        var orderItems = new List<PharmacyOrderItem>();
        foreach (var item in items)
        {
            if (!allMedicines.TryGetValue(item.MedicineName, out var medicine))
            {
                model.MedicineOrderError = $"Ліки '{item.MedicineName}' недоступні або прострочені.";
                return View(nameof(Voice), model);
            }

            if (item.Quantity > medicine.Quantity)
            {
                model.MedicineOrderError = $"Для '{medicine.Name}' доступно лише {medicine.Quantity} шт.";
                return View(nameof(Voice), model);
            }

            orderItems.Add(new PharmacyOrderItem
            {
                MedicineGuid = medicine.MedicineGuid,
                MedicineName = medicine.Name,
                Quantity = item.Quantity,
                UnitPrice = medicine.UnitPrice ?? 0m
            });
        }

        var order = new PharmacyOrder
        {
            CustomerName = "Голосове замовлення",
            CustomerPhone = "—",
            OrderedAt = DateTime.Now,
            Status = OrderStatus.Ordered,
            Items = orderItems
        };

        _orderStore.Add(order);
        model.CreatedMedicineOrder = order;
        TempData["Success"] = $"Створено рекомендоване замовлення: {order.MedicinesSummary}.";
        return View(nameof(Voice), model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateVoiceMedicineOrder(string recognizedText)
    {
        var model = BuildVoiceOrderViewModel(recognizedText);
        var orderItems = model.MedicineOrderItems.ToList();

        if (orderItems.Count == 0)
        {
            model.MedicineOrderError = "Не вдалося знайти ліки для голосового замовлення.";
            return View(nameof(Voice), model);
        }

        var allMedicines = _medicineStore.GetAll()
            .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value.Date >= DateTime.Today && x.Quantity > 0 && x.UnitPrice.HasValue && x.UnitPrice.Value > 0)
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var item in orderItems)
        {
            if (!allMedicines.TryGetValue(item.MedicineName, out var medicine))
            {
                model.MedicineOrderError = $"Ліки '{item.MedicineName}' недоступні або прострочені.";
                return View(nameof(Voice), model);
            }

            if (item.Quantity > medicine.Quantity)
            {
                model.MedicineOrderError = $"Для '{medicine.Name}' доступно лише {medicine.Quantity} шт.";
                return View(nameof(Voice), model);
            }

            item.MedicineGuid = medicine.MedicineGuid;
            item.UnitPrice = medicine.UnitPrice ?? 0m;
        }

        var order = new PharmacyOrder
        {
            CustomerName = "Голосове замовлення",
            CustomerPhone = "—",
            OrderedAt = DateTime.Now,
            Status = OrderStatus.Ordered,
            Items = orderItems.Select(x => new PharmacyOrderItem
            {
                MedicineGuid = x.MedicineGuid,
                MedicineName = x.MedicineName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice
            }).ToList()
        };

        _orderStore.Add(order);
        model.CreatedMedicineOrder = order;
        model.MedicineSuggestedPrompt ??= BuildMedicineSuggestedPrompt(model.MedicineMatches, orderItems);
        TempData["Success"] = $"Створено голосове замовлення: {order.MedicinesSummary}.";
        return View(nameof(Voice), model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UseVoiceSelection(string selectedMedicineName)
    {
        return RedirectToAction(nameof(Index), new { medicineCatalogSearch = selectedMedicineName });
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

            item.MedicineGuid = medicine.MedicineGuid;
            item.UnitPrice = medicine.UnitPrice ?? 0m;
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
                || (x.Description ?? string.Empty).Contains(medicineCatalogSearch, StringComparison.OrdinalIgnoreCase)
                || (x.Category ?? string.Empty).Contains(medicineCatalogSearch, StringComparison.OrdinalIgnoreCase));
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

    private VoiceOrderViewModel BuildVoiceOrderViewModel(string? text)
    {
        var normalizedTokens = _textNormalizer.Tokenize(text);
        var inputTokenSet = normalizedTokens.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var normalized = string.Join(' ', normalizedTokens);

        var matchedSymptoms = _db.Symptoms
            .AsNoTracking()
            .ToList()
            .Where(symptom => MatchesSymptom(symptom, inputTokenSet))
            .OrderBy(symptom => symptom.Name)
            .ToList();

        var symptomIds = matchedSymptoms.Select(x => x.Id).ToList();
        var allMedicines = _db.Medicines
            .AsNoTracking()
            .Include(x => x.MedicineSymptoms)
                .ThenInclude(x => x.Symptom)
            .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value.Date >= DateTime.Today && x.Quantity > 0 && x.UnitPrice.HasValue && x.UnitPrice.Value > 0)
            .ToList();

        var suggestedMedicines = allMedicines
            .Where(x => x.MedicineSymptoms.Any(ms => symptomIds.Contains(ms.SymptomId)))
            .OrderByDescending(x => x.MedicineSymptoms.Count(ms => symptomIds.Contains(ms.SymptomId)))
            .ThenBy(x => x.UnitPrice)
            .ThenBy(x => x.Name)
            .Take(6)
            .ToList();

        var recommendedOrderItems = BuildRecommendedOrderItems(matchedSymptoms, allMedicines);
        var prompt = BuildSuggestedPrompt(matchedSymptoms, recommendedOrderItems);
        var medicineMatches = FindMedicineMatches(text, allMedicines).ToList();
        var medicineOrderItems = BuildMedicineOrderItems(text, medicineMatches).ToList();
        var medicineQuantity = medicineOrderItems.Sum(x => x.Quantity);
        var medicinePrompt = BuildMedicineSuggestedPrompt(medicineMatches, medicineOrderItems);

        return new VoiceOrderViewModel
        {
            RecognizedText = text,
            NormalizedText = normalized,
            MatchedSymptoms = matchedSymptoms,
            SuggestedMedicines = suggestedMedicines,
            RecommendedOrderItems = recommendedOrderItems,
            SuggestedPrompt = prompt,
            SelectedMedicineName = suggestedMedicines.FirstOrDefault()?.Name,
            MedicineRecognizedText = text,
            MedicineNormalizedText = normalized,
            MedicineSuggestedPrompt = medicinePrompt,
            MedicineMatches = medicineMatches,
            MedicineOrderItems = medicineOrderItems,
            MedicineQuantity = medicineQuantity
        };
    }

    private static IReadOnlyList<RecommendedOrderItemViewModel> BuildRecommendedOrderItems(IReadOnlyList<Symptom> matchedSymptoms, IReadOnlyList<MedicineItem> allMedicines)
    {
        if (matchedSymptoms.Count == 0)
        {
            return [];
        }

        var items = new List<RecommendedOrderItemViewModel>();
        var usedMedicineNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var symptom in matchedSymptoms)
        {
            var symptomMedicines = allMedicines
                .Where(m => m.MedicineSymptoms.Any(ms => ms.SymptomId == symptom.Id))
                .OrderBy(x => x.UnitPrice)
                .ThenBy(x => x.Name)
                .ToList();

            var medicine = symptomMedicines.FirstOrDefault(x => !usedMedicineNames.Contains(x.Name)) ?? symptomMedicines.FirstOrDefault();
            if (medicine is null || medicine.UnitPrice is null)
            {
                continue;
            }

            items.Add(new RecommendedOrderItemViewModel
            {
                SymptomName = symptom.Name,
                MedicineName = medicine.Name,
                UnitPrice = medicine.UnitPrice.Value,
                Quantity = 1
            });

            usedMedicineNames.Add(medicine.Name);
        }

        return items
            .OrderBy(x => x.UnitPrice)
            .ThenBy(x => x.MedicineName)
            .ToList();
    }

    private static IEnumerable<MedicineItem> FindMedicineMatches(string? text, IReadOnlyList<MedicineItem> allMedicines)
    {
        var normalizedText = (text ?? string.Empty).Trim();
        if (normalizedText.Length == 0)
        {
            return [];
        }

        var tokens = Regex.Split(normalizedText, "\\s+")
            .Select(x => x.Trim())
            .Where(x => x.Length > 0)
            .ToArray();

        var medicineNames = allMedicines
            .OrderByDescending(m => m.Name.Length)
            .Select(m => m.Name)
            .ToArray();

        var matches = new List<MedicineItem>();
        foreach (var name in medicineNames)
        {
            if (normalizedText.Contains(name, StringComparison.OrdinalIgnoreCase)
                || tokens.Any(t => name.Contains(t, StringComparison.OrdinalIgnoreCase)))
            {
                var medicine = allMedicines.First(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (!matches.Any(x => x.Name.Equals(medicine.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    matches.Add(medicine);
                }
            }
        }

        if (matches.Count > 0)
        {
            return matches.OrderBy(x => x.UnitPrice).ThenBy(x => x.Name).ToList();
        }

        return allMedicines
            .Where(m => tokens.Any(t => (m.Name + " " + (m.Description ?? string.Empty) + " " + (m.Category ?? string.Empty) + " " + (m.ActiveIngredient ?? string.Empty)).Contains(t, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(x => x.UnitPrice)
            .ThenBy(x => x.Name)
            .ToList();
    }

    private static IEnumerable<PharmacyOrderItem> BuildMedicineOrderItems(string? text, IReadOnlyList<MedicineItem> medicineMatches)
    {
        if (medicineMatches.Count == 0)
        {
            return [];
        }

        var normalizedText = (text ?? string.Empty).Trim();
        var tokens = Regex.Split(normalizedText, "\\s+")
            .Select(x => x.Trim())
            .Where(x => x.Length > 0)
            .ToArray();

        var items = new List<PharmacyOrderItem>();
        foreach (var medicine in medicineMatches)
        {
            var quantity = ParseQuantityForMedicine(medicine, normalizedText, tokens);
            if (quantity <= 0)
            {
                quantity = 1;
            }

            items.Add(new PharmacyOrderItem
            {
                MedicineGuid = medicine.MedicineGuid,
                MedicineName = medicine.Name,
                Quantity = quantity,
                UnitPrice = medicine.UnitPrice ?? 0m
            });
        }

        return items;
    }

    private static int ParseQuantityForMedicine(MedicineItem medicine, string normalizedText, IReadOnlyList<string> tokens)
    {
        var namePattern = Regex.Escape(medicine.Name);
        var index = Regex.Match(normalizedText, namePattern, RegexOptions.IgnoreCase).Index;
        var tail = index >= 0 && index < normalizedText.Length ? normalizedText[index..] : normalizedText;

        var quantity = ParseQuantityFromText(tail);
        if (quantity > 0)
        {
            return quantity;
        }

        quantity = ParseQuantityFromText(normalizedText);
        if (quantity > 0)
        {
            return quantity;
        }

        if (tokens.Any(x => x.Equals("два", StringComparison.OrdinalIgnoreCase) || x.Equals("дві", StringComparison.OrdinalIgnoreCase)))
        {
            return 2;
        }

        if (tokens.Any(x => x.Equals("три", StringComparison.OrdinalIgnoreCase)))
        {
            return 3;
        }

        return 1;
    }

    private static int ParseQuantityFromText(string text)
    {
        var digitMatch = Regex.Match(text, @"\b(\d+)\b");
        if (digitMatch.Success && int.TryParse(digitMatch.Groups[1].Value, out var parsedDigits))
        {
            return parsedDigits;
        }

        foreach (var word in QuantityWords)
        {
            if (Regex.IsMatch(text, $@"\b{Regex.Escape(word)}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            {
                return word switch
                {
                    "два" or "дві" => 2,
                    "три" => 3,
                    "чотири" => 4,
                    "п'ять" or "п’ять" => 5,
                    "шість" => 6,
                    "сім" => 7,
                    "вісім" => 8,
                    "дев'ять" => 9,
                    "десять" => 10,
                    _ => 1
                };
            }
        }

        return 0;
    }

    private static string ExtractQuantityText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var quantityPatterns = new[]
        {
            @"\b(\d+)\s*(?:шт|штук|таблеток|табл|капсул|капсули|пачок|упаковок|пакетів)\b",
            @"\b(один|одну|одна|дві|два|три|чотири|п'ять|п’ять|шість|сім|вісім|дев'ять|десять)\b"
        };

        foreach (var pattern in quantityPatterns)
        {
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
        }

        return string.Empty;
    }

    private static string RemoveQuantityText(string text, string quantityText)
    {
        if (string.IsNullOrWhiteSpace(quantityText))
        {
            return text;
        }

        return Regex.Replace(text, $@"\b{Regex.Escape(quantityText)}\b\s*(?:шт|штук|таблеток|табл|капсул|капсули|пачок|упаковок|пакетів)?", string.Empty, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant).Trim();
    }

    private static int ParseIntLoose(string value, int fallback)
    {
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
        {
            return parsed;
        }

        return value.ToLowerInvariant() switch
        {
            "один" or "одну" or "одна" => 1,
            "два" or "дві" => 2,
            "три" => 3,
            "чотири" => 4,
            "п'ять" or "п’ять" => 5,
            "шість" => 6,
            "сім" => 7,
            "вісім" => 8,
            "дев'ять" => 9,
            "десять" => 10,
            _ => fallback
        };
    }

    private static string BuildMedicineSuggestedPrompt(IEnumerable<MedicineItem> medicineMatches, IEnumerable<PharmacyOrderItem> orderItems)
    {
        var names = medicineMatches.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (names.Count == 0)
        {
            return "Скажіть назву ліків, наприклад: Парацетамол 2 або Амоксиклав, Но-шпа.";
        }

        var itemsText = orderItems.Any()
            ? string.Join(", ", orderItems.Select(x => $"{x.MedicineName} x{x.Quantity}"))
            : string.Join(", ", names);

        return $"Знайдено ліки: {itemsText}. Щоб створити одне замовлення, підтвердьте оформлення.";
    }

    private static string? BuildSuggestedPrompt(IReadOnlyList<Symptom> matchedSymptoms, IReadOnlyList<RecommendedOrderItemViewModel> recommendedOrderItems)
    {
        if (matchedSymptoms.Count == 0)
        {
            return "Опишіть симптоми, і система підбере набір ліків та рекомендовані позиції.";
        }

        var symptomText = string.Join(", ", matchedSymptoms.Select(x => x.Name));
        var medicinesText = recommendedOrderItems.Count == 0
            ? "немає доступних позицій"
            : string.Join(", ", recommendedOrderItems.Select(x => x.MedicineName));

        return $"Симптоми: {symptomText}. Рекомендований набір: {medicinesText}.";
    }

    private bool MatchesSymptom(Symptom symptom, ISet<string> tokens)
    {
        var symptomTokens = _textNormalizer.Tokenize($"{symptom.Name} {symptom.SearchTerms} {symptom.Description}");
        return symptomTokens.Any(tokens.Contains);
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
