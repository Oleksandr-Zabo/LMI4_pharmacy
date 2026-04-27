using pharmacy.Models;

namespace pharmacy.Services;

public class InMemoryOrderStore : IOrderStore
{
    private readonly List<PharmacyOrder> _orders =
    [
        new PharmacyOrder
        {
            Id = 1,
            CustomerName = "Іван Петренко",
            CustomerPhone = "+380671234512",
            OrderedAt = DateTime.Now.AddHours(-5),
            Status = OrderStatus.Ordered,
            Items =
            [
                new PharmacyOrderItem { MedicineName = "Парацетамол", Quantity = 2, UnitPrice = 38.50m },
                new PharmacyOrderItem { MedicineName = "Но-Шпа", Quantity = 1, UnitPrice = 95.00m }
            ]
        },
        new PharmacyOrder
        {
            Id = 2,
            CustomerName = "Олена Коваль",
            CustomerPhone = "+380991117712",
            OrderedAt = DateTime.Now.AddHours(-2),
            Status = OrderStatus.PickedUp,
            Items =
            [
                new PharmacyOrderItem { MedicineName = "Ібупрофен", Quantity = 1, UnitPrice = 61.00m }
            ]
        },
        new PharmacyOrder
        {
            Id = 3,
            CustomerName = "Марко Бондар",
            CustomerPhone = "+380501234312",
            OrderedAt = DateTime.Now.AddHours(-1),
            Status = OrderStatus.Ordered,
            Items =
            [
                new PharmacyOrderItem { MedicineName = "Цитрамон", Quantity = 1, UnitPrice = 29.90m },
                new PharmacyOrderItem { MedicineName = "Парацетамол", Quantity = 1, UnitPrice = 38.50m }
            ]
        }
    ];

    private int _nextId = 4;

    public IReadOnlyList<PharmacyOrder> GetAll() => _orders.OrderByDescending(x => x.OrderedAt).ToList();

    public PharmacyOrder Add(PharmacyOrder order)
    {
        order.Id = _nextId++;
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
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            OrderedAt = order.OrderedAt,
            Status = order.Status,
            Items = order.Items.Select(x => new PharmacyOrderItem
            {
                MedicineName = x.MedicineName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice
            }).ToList()
        };
    }
}
