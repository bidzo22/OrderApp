using OrderApp.Models;

namespace OrderApp.Services
{
    public interface IOrderQueueService
    {
        Task<string> SendOrderAsync(OrderMessage order);
    }
}