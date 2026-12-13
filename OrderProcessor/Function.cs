using System.Text.Json;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using OrderProcessor.Models;
using OrderProcessor.Services;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace OrderProcessor
{
    public class Function
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public Task FunctionHandler(SQSEvent sqsEvent, ILambdaContext context)
        {
            context.Logger.LogInformation($"Отримано повідомлень з SQS: {sqsEvent.Records.Count}");

            foreach (var record in sqsEvent.Records)
            {
                ProcessMessage(record, context);
            }

            return Task.CompletedTask;
        }

        private static void ProcessMessage(SQSEvent.SQSMessage record, ILambdaContext context)
        {
            OrderMessage? order;

            try
            {
                order = JsonSerializer.Deserialize<OrderMessage>(record.Body, JsonOptions);
            }
            catch (JsonException ex)
            {
                context.Logger.LogError($"Невалідний JSON у повідомленні {record.MessageId}: {ex.Message}");
                return;
            }

            if (order == null)
            {
                context.Logger.LogError($"Порожнє повідомлення {record.MessageId}");
                return;
            }

            OrderCalculation calc;

            try
            {
                calc = OrderCalculator.Calculate(order);
            }
            catch (ArgumentException ex)
            {
                context.Logger.LogError($"Помилка даних у замовленні {order.OrderId}: {ex.Message}");
                return;
            }

            var log = $"""
                ========== ЗАМОВЛЕННЯ {order.OrderId} ==========
                Клієнт:            {order.CustomerName}
                Товар:             {order.ProductName}
                Ціна за одиницю:   {order.Price:0.00} грн
                Кількість:         {order.Quantity}
                Тип доставки:      {order.DeliveryType}
                ------------------------------------------------
                Початкова сума:    {calc.Subtotal:0.00} грн
                Знижка:            {calc.DiscountPercent}% (-{calc.DiscountAmount:0.00} грн) | {calc.DiscountReason}
                Вартість доставки: {calc.DeliveryCost:0.00} грн | {calc.DeliveryReason}
                ФІНАЛЬНА СУМА:     {calc.FinalTotal:0.00} грн
                ================================================
                """;

            context.Logger.LogInformation(log);
        }
    }
}