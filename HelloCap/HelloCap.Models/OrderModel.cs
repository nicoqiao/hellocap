namespace HelloCap.Models
{
    public class OrderModel
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public int Count { get; set; }

        public decimal Price { get; set; }
        
        public string PaymentMethod { get; set; }
    }
}