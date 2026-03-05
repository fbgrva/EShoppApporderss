using EShopp.Aplication.Abstacts;
using EShopp.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace EShopp.Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;

        public OrderController(IOrderService orderService, IProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAllOrdersAsync() ?? Enumerable.Empty<Order>();
            return View(orders.ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var products = await _productService.GetAllProductAsync();
            ViewBag.Products = (products ?? Enumerable.Empty<Product>()).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List<int> productIds)
        {
            try
            {
                productIds ??= new List<int>();

                await _orderService.CreateOrderAsync(productIds);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                var products = await _productService.GetAllProductAsync();
                ViewBag.Products = (products ?? Enumerable.Empty<Product>()).ToList();

                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _orderService.RemoveOrder(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
