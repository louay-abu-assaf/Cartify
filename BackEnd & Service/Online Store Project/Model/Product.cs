namespace Online_Store_Project.Model
{
    public sealed class Product
    {
        public int ProductID { get; init; }
        public string ProductName { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int Quantity { get; init; }
        public DateTime CreatedDate { get; init; }
    }
}
