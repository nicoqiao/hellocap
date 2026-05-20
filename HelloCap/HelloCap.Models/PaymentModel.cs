namespace HelloCap.Models
{
    public class PaymentModel
    {
        public int Id { get; set; }
        
        public int OrderId { get; set; }
        
        public string PaymentMethod { get; set; }
    }
}