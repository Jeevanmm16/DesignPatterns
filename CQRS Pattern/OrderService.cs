public class OrderService
{
    private readonly List<Order> _orders;
    public OrderService()
    {
        _orders = new List<Order>();
    }

    // Write
    public void PlaceOrder(Order order)
    {
        order.Id = _orders.Count + 1;
        _orders.Add(order);
        Console.WriteLine("Order placed successfully!");
    }

    // Read
    public void GetOrderById(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);

        if (order == null)
        {
            Console.WriteLine($"Order with Id {id} not found.");
            return;
        }

        Console.WriteLine($"GetOrderById({id}) = Order with {order.Items.Count} items, Total {order.Total}");
    }
}