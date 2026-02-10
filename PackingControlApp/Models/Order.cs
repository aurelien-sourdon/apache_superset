namespace PackingControlApp.Models;

public class Order
{
    public string OrderId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public bool IsFullyPacked => Items.All(i => i.IsFullyPacked);
}

public enum OrderStatus
{
    Pending,
    Packing,
    Packed,
    Shipped
}
