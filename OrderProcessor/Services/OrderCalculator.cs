using OrderProcessor.Models;

namespace OrderProcessor.Services
{
    public static class OrderCalculator
    {
        private const decimal StandardDeliveryCost = 100m;
        private const decimal StandardFreeFrom = 3000m;
        private const decimal ExpressDeliveryCost = 250m;
        private const decimal ExpressHalfPriceFrom = 10000m;

        public static OrderCalculation Calculate(OrderMessage order)
        {
            if (order.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than zero");
            }

            if (order.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero");
            }

            var subtotal = Math.Round(order.Price * order.Quantity, 2);

            var (discountPercent, discountReason) = GetDiscount(subtotal, order.Quantity);
            var discountAmount = Math.Round(subtotal * discountPercent / 100m, 2);
            var afterDiscount = subtotal - discountAmount;

            var (deliveryCost, deliveryReason) = GetDelivery(order.DeliveryType, afterDiscount);

            return new OrderCalculation
            {
                Subtotal = subtotal,
                DiscountPercent = discountPercent,
                DiscountAmount = discountAmount,
                DiscountReason = discountReason,
                DeliveryCost = deliveryCost,
                DeliveryReason = deliveryReason,
                FinalTotal = Math.Round(afterDiscount + deliveryCost, 2)
            };
        }

        private static (decimal Percent, string Reason) GetDiscount(decimal subtotal, int quantity)
        {
            if (quantity >= 10)
            {
                return (15m, "Оптове замовлення: кількість від 10 шт.");
            }

            if (subtotal >= 20000m)
            {
                return (10m, "Велике замовлення: сума від 20 000 грн");
            }

            if (quantity >= 5 || subtotal >= 5000m)
            {
                return (5m, "Кількість від 5 шт. або сума від 5 000 грн");
            }

            return (0m, "Умови знижки не виконані");
        }

        private static (decimal Cost, string Reason) GetDelivery(string deliveryType, decimal amount)
        {
            switch (deliveryType)
            {
                case "Pickup":
                    return (0m, "Самовивіз безкоштовно");

                case "Standard":
                    return amount >= StandardFreeFrom
                        ? (0m, "Стандартна: безкоштовно від 3 000 грн")
                        : (StandardDeliveryCost, "Стандартна: 100 грн");

                case "Express":
                    return amount >= ExpressHalfPriceFrom
                        ? (ExpressDeliveryCost / 2, "Експрес: -50% від 10 000 грн")
                        : (ExpressDeliveryCost, "Експрес: 250 грн");

                default:
                    throw new ArgumentException($"Unknown delivery type: {deliveryType}");
            }
        }
    }
}