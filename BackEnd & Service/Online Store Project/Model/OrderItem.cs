namespace Online_Store_Project.Model
{
    public sealed class OrderItem
    {
        public int OrderItemID { get; init; }
        public int OrderID { get; init; }
        public int ProductID { get; init; }
        public string ProductName { get; init; } = string.Empty;
        public int Quantity { get; init; }
        public decimal Price { get; init; }
        public decimal LineTotal { get; init; }
    }
}
