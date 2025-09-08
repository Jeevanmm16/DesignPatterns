public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public List<OrderItem> Items { get; set; }
    public decimal Total => Items.Sum(i => i.Price * i.Quantity);
}