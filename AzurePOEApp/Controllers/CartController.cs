using AzurePOEApp.Models;
using AzurePOEApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AzurePOEApp.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<CartController> _logger;

        public CartController(
            ICartService cartService,
            IOrderService orderService,
            UserManager<ApplicationUser> userManager,
            ILogger<CartController> logger)
        {
            _cartService = cartService;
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

                var cart = await _cartService.GetCartByUserIdAsync(user.Id);
                return View(cart ?? new Cart { UserId = user.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting cart: {ex.Message}");
                return View(new Cart());
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return Redirect("/Identity/Account/Login");

                if (quantity <= 0)
                    quantity = 1;

                await _cartService.AddToCartAsync(user.Id, productId, quantity);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding to cart: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            try
            {
                await _cartService.RemoveFromCartAsync(cartItemId);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing from cart: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            try
            {
                await _cartService.UpdateQuantityAsync(cartItemId, quantity);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating quantity: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return Redirect("/Identity/Account/Login");

                var shippingAddress = $"{user.Address}, {user.City}, {user.State} {user.ZipCode}";
                var order = await _orderService.CreateOrderFromCartAsync(user.Id, shippingAddress);

                if (order == null)
                {
                    ModelState.AddModelError("", "Error creating order");
                    return RedirectToAction(nameof(Index));
                }

                return RedirectToAction("Details", "Orders", new { id = order.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error during checkout: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
