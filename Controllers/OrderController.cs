using Microsoft.AspNetCore.Mvc;
using OrderApp.Models;

namespace OrderApp.Controllers
{
    public class OrderController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new OrderViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(OrderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var orderId = Guid.NewGuid().ToString("N")[..8].ToUpper();

            TempData["OrderId"] = orderId;
            TempData["CustomerName"] = model.CustomerName;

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