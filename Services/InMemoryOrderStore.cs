using pharmacy.Models;

namespace pharmacy.Services;

public class InMemoryOrderStore : IOrderStore
{
    private readonly List<PharmacyOrder> _orders =
    [
        new PharmacyOrder
        {
            Id = 1,
            OrderGuid = Guid.NewGuid(),
            CustomerName = "Іван Петренко",
            CustomerPhone = "+380671234512",
            OrderedAt = DateTime.Now.AddHours(-5),
            Status = OrderStatus.Ordered,
            Items =
            [
                new PharmacyOrderItem { MedicineGuid = Guid.NewGuid(), MedicineName = "Парацетамол", Quantity = 2, UnitPrice = 38.50m },
                new PharmacyOrderItem { MedicineGuid = Guid.NewGuid(), MedicineName = "Но-Шпа", Quantity = 1, UnitPrice = 95.00m }
            ]
        },
        new PharmacyOrder
        {
            Id = 2,
            OrderGuid = Guid.NewGuid(),
            CustomerName = "Олена Коваль",
            CustomerPhone = "+380991117712",
            OrderedAt = DateTime.Now.AddHours(-2),
            Status = OrderStatus.PickedUp,
            Items =
            [
                new PharmacyOrderItem { MedicineGuid = Guid.NewGuid(), MedicineName = "Ібупрофен", Quantity = 1, UnitPrice = 61.00m }
            ]
        },
        new PharmacyOrder
        {
            Id = 3,
            OrderGuid = Guid.NewGuid(),
            CustomerName = "Марко Бондар",
            CustomerPhone = "+380501234312",
            OrderedAt = DateTime.Now.AddHours(-1),
            Status = OrderStatus.Ordered,
            Items =
            [
                new PharmacyOrderItem { MedicineGuid = Guid.NewGuid(), MedicineName = "Цитрамон", Quantity = 1, UnitPrice = 29.90m },
                new PharmacyOrderItem { MedicineGuid = Guid.NewGuid(), MedicineName = "Парацетамол", Quantity = 1, UnitPrice = 38.50m }
            ]
        }
    ];

    private int _nextId = 4;

    public IReadOnlyList<PharmacyOrder> GetAll() => _orders.OrderByDescending(x => x.OrderedAt).ToList();

    public PharmacyOrder Add(PharmacyOrder order)
    {
        order.Id = _nextId++;
        order.EnsureGuid();
        foreach (var item in order.Items)
        {
            if (item.MedicineGuid == Guid.Empty)
            {
                item.MedicineGuid = Guid.NewGuid();
            }
        }

        _orders.Add(CloneOrder(order));
        return order;
    }

    public bool MarkPickedUp(int orderId)
    {
        var order = _orders.FirstOrDefault(x => x.Id == orderId);
        if (order is null || order.Status != OrderStatus.Ordered)
        {
            return false;
        }

        order.Status = OrderStatus.PickedUp;
        return true;
    }

    private static PharmacyOrder CloneOrder(PharmacyOrder order)
    {
        return new PharmacyOrder
        {
            Id = order.Id,
            OrderGuid = order.OrderGuid,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            OrderedAt = order.OrderedAt,
            Status = order.Status,
            Items = order.Items.Select(x => new PharmacyOrderItem
            {
                MedicineGuid = x.MedicineGuid,
                MedicineName = x.MedicineName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice
            }).ToList()
        };
    }
}
