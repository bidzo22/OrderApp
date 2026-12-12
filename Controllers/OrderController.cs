using Microsoft.AspNetCore.Mvc;
using OrderApp.Models;
using OrderApp.Services;

namespace OrderApp.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderQueueService _queueService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderQueueService queueService, ILogger<OrderController> logger)
        {
            _queueService = queueService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new OrderViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(OrderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var order = new OrderMessage
            {
                OrderId = Guid.NewGuid().ToString("N")[..8].ToUpper(),
                CustomerName = model.CustomerName.Trim(),
                ProductName = model.ProductName.Trim(),
                Price = model.Price,
                Quantity = model.Quantity,
                DeliveryType = model.DeliveryType,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                await _queueService.SendOrderAsync(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send order {OrderId} to SQS", order.OrderId);
                ModelState.AddModelError(string.Empty, "Не вдалося відправити замовлення. Спробуйте пізніше.");
                return View(model);
            }

            TempData["OrderId"] = order.OrderId;
            TempData["CustomerName"] = order.CustomerName;

            return RedirectToAction(nameof(Success));
        }

        [HttpGet]
        public IActionResult Success()
        {
            if (TempData["OrderId"] == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.OrderId = TempData["OrderId"];
            ViewBag.CustomerName = TempData["CustomerName"];
            return View();
        }
    }
}