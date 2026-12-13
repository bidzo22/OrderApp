namespace OrderProcessor.Models
{
    public class OrderMessage
    {
        public string OrderId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string DeliveryType { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}