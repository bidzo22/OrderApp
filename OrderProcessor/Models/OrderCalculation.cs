namespace OrderProcessor.Models
{
    public class OrderCalculation
    {
        public decimal Subtotal { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public string DiscountReason { get; set; } = string.Empty;
        public decimal DeliveryCost { get; set; }
        public string DeliveryReason { get; set; } = string.Empty;
        public decimal FinalTotal { get; set; }
    }
}