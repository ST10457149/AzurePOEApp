using AzurePOEApp.Data;
using AzurePOEApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AzurePOEApp.Services
{
    public interface ICartService
    {
        Task<Cart?> GetCartByUserIdAsync(int userId);
        Task<Cart> GetOrCreateCartAsync(int userId);
        Task<CartItem?> AddToCartAsync(int userId, int productId, int quantity);
        Task<bool> RemoveFromCartAsync(int cartItemId);
        Task<bool> UpdateQuantityAsync(int cartItemId, int quantity);
        Task<bool> ClearCartAsync(int cartId);
        Task<decimal> GetCartTotalAsync(int cartId);
    }

    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CartService> _logger;

        public CartService(ApplicationDbContext context, ILogger<CartService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Cart?> GetCartByUserIdAsync(int userId)
        {
            try
            {
                return await _context.Carts
                    .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting cart: {ex.Message}");
                return null;
            }
        }

        public async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            if (cart != null)
                return cart;

            cart = new Cart { UserId = userId };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            return cart;
        }

        public async Task<CartItem?> AddToCartAsync(int userId, int productId, int quantity)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId);
                var product = await _context.Products.FindAsync(productId);

                if (product == null)
                {
                    _logger.LogWarning($"Product {productId} not found");
                    return null;
                }

                var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

                if (existingItem != null)
                {
                    existingItem.Quantity += quantity;
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = productId,
                        Quantity = quantity,
                        UnitPrice = product.Price
                    };
                    _context.CartItems.Add(cartItem);
                    existingItem = cartItem;
                }

                await UpdateCartTotalsAsync(cart.Id);
                await _context.SaveChangesAsync();
                return existingItem;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding to cart: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> RemoveFromCartAsync(int cartItemId)
        {
            try
            {
                var cartItem = await _context.CartItems.FindAsync(cartItemId);
                if (cartItem == null)
                    return false;

                var cartId = cartItem.CartId;
                _context.CartItems.Remove(cartItem);
                await UpdateCartTotalsAsync(cartId);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing from cart: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateQuantityAsync(int cartItemId, int quantity)
        {
            try
            {
                var cartItem = await _context.CartItems.FindAsync(cartItemId);
                if (cartItem == null)
                    return false;

                if (quantity <= 0)
                    return await RemoveFromCartAsync(cartItemId);

                cartItem.Quantity = quantity;
                await UpdateCartTotalsAsync(cartItem.CartId);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating quantity: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ClearCartAsync(int cartId)
        {
            try
            {
                var cartItems = _context.CartItems.Where(ci => ci.CartId == cartId);
                _context.CartItems.RemoveRange(cartItems);
                await UpdateCartTotalsAsync(cartId);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error clearing cart: {ex.Message}");
                return false;
            }
        }

        public async Task<decimal> GetCartTotalAsync(int cartId)
        {
            try
            {
                var total = await _context.CartItems
                    .Where(ci => ci.CartId == cartId)
                    .SumAsync(ci => ci.Quantity * ci.UnitPrice);
                return total;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error calculating cart total: {ex.Message}");
                return 0;
            }
        }

        private async Task UpdateCartTotalsAsync(int cartId)
        {
            var cart = await _context.Carts.FindAsync(cartId);
            if (cart == null)
                return;

            var cartItems = _context.CartItems.Where(ci => ci.CartId == cartId);
            cart.TotalItems = await cartItems.SumAsync(ci => ci.Quantity);
            cart.TotalPrice = await cartItems.SumAsync(ci => ci.Quantity * ci.UnitPrice);
            cart.UpdatedAt = DateTime.UtcNow;
        }
    }
}
