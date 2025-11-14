using AzurePOEApp.Models;
using AzurePOEApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AzurePOEApp.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(
            IOrderService orderService,
            UserManager<ApplicationUser> userManager,
            ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return Redirect("/Identity/Account/Login");

                var orders = await _orderService.GetUserOrdersAsync(user.Id);
                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting orders: {ex.Message}");
                return View(new List<Order>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                    return NotFound();

                var user = await _userManager.GetUserAsync(User);
                if (user?.Id != order.UserId && !User.IsInRole("Admin"))
                    return Forbid();

                return View(order);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting order details: {ex.Message}");
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                    return NotFound();

                var user = await _userManager.GetUserAsync(User);
                if (user?.Id != order.UserId && !User.IsInRole("Admin"))
                    return Forbid();

                var result = await _orderService.CancelOrderAsync(id);
                if (result)
                    return RedirectToAction(nameof(Details), new { id });

                ModelState.AddModelError("", "Cannot cancel this order");
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error cancelling order: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
