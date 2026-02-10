using PackingControlApp.Models;

namespace PackingControlApp.Services;

public class OrderService
{
    private List<Order> _orders = new()
    {
        new Order
        {
            OrderId = "ORD-001",
            CustomerName = "John Doe",
            Items = new List<OrderItem>
            {
                new OrderItem { SKU = "SKU-100", Description = "Wireless Mouse", Quantity = 2, Barcode = "12345678" },
                new OrderItem { SKU = "SKU-101", Description = "Mechanical Keyboard", Quantity = 1, Barcode = "87654321" }
            }
        },
        new Order
        {
            OrderId = "ORD-002",
            CustomerName = "Jane Smith",
            Items = new List<OrderItem>
            {
                new OrderItem { SKU = "SKU-200", Description = "USB-C Cable", Quantity = 5, Barcode = "11223344" },
                new OrderItem { SKU = "SKU-201", Description = "Power Bank", Quantity = 1, Barcode = "44332211" }
            }
        }
    };

    public Order? GetOrder(string orderId)
    {
        return _orders.FirstOrDefault(o => o.OrderId.Equals(orderId, StringComparison.OrdinalIgnoreCase));
    }

    public void SaveOrder(Order order)
    {
        // In a real app, this would update a database.
        var existingOrder = _orders.FirstOrDefault(o => o.OrderId == order.OrderId);
        if (existingOrder != null)
        {
            _orders.Remove(existingOrder);
            _orders.Add(order);
        }
    }
}
