using System.Text.Json;
using Amazon.SQS;
using Amazon.SQS.Model;
using OrderApp.Models;

namespace OrderApp.Services
{
    public class OrderQueueService : IOrderQueueService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly IAmazonSQS _sqs;
        private readonly string _queueUrl;
        private readonly ILogger<OrderQueueService> _logger;

        public OrderQueueService(IAmazonSQS sqs, IConfiguration configuration, ILogger<OrderQueueService> logger)
        {
            _sqs = sqs;
            _logger = logger;
            _queueUrl = configuration["AwsSqs:QueueUrl"]
                ?? throw new InvalidOperationException("AwsSqs:QueueUrl is not configured");
        }

        public async Task<string> SendOrderAsync(OrderMessage order)
        {
            var json = JsonSerializer.Serialize(order, JsonOptions);

            var request = new SendMessageRequest
            {
                QueueUrl = _queueUrl,
                MessageBody = json
            };

            var response = await _sqs.SendMessageAsync(request);

            _logger.LogInformation("Order {OrderId} sent to SQS. MessageId: {MessageId}", order.OrderId, response.MessageId);

            return response.MessageId;
        }
    }
}