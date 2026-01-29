using E_Commerce_Simple_.Data;
using E_Commerce_Simple_.DTOs;
using E_Commerce_Simple_.Interfaces;
using E_Commerce_Simple_.Mapping;
using E_Commerce_Simple_.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace E_Commerce_Simple_.Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        public CartService(ApplicationDbContext _context )
        {
           this._context = _context;
        }
        /// <summary>
        /// Add item to cart
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<CartItemDTO> AddToCart(AddToCartRequest request)
        {
            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null)
            {
                throw new Exception("Product not found");
            }
            var existing = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c =>
                c.UserId == request.UserId &&
                c.ProductId == request.ProductId);
            if (existing != null)
            {
                existing.Quantity += request.Quantity;
                //_context.CartItems.Update(existing);
                await _context.SaveChangesAsync();
                return MapToDTO(existing);
            }
            var cartItem = new CartItem
            {
                UserId = request.UserId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                AddedAt = DateTime.Now
            };
            _context.CartItems.Add(cartItem);
            await _context.SaveChangesAsync();
            cartItem.Product = product;
            return MapToDTO(cartItem);
        }

        
        /// <summary>
        /// Get cart items for a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<CartItemDTO>> GetCart(string userId)
        {
            var items = await  _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();
           return items.Select(MapToDTO).ToList();
        }
        /// <summary>
        ///  Clear cart for a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<bool> ClearCart(string userId)
        {
            var items = await _context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
            return true;
        }
        /// <summary>
        /// Remove item from cart by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> RemoveFromCart(int id)
        {
            var cartItem = await _context.CartItems.FindAsync(id);
            if (cartItem == null)
            {
                return false;
            }
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return true;
        }
        /// <summary>
        ///  Map CartItem to CartItemDTO
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private CartItemDTO MapToDTO(CartItem item)
        {
            return new CartItemDTO
            {
                Id = item.Id,
                ProductId = item.ProductId,
                Product = item.Product != null ? new ProductDTO
                {
                    Id = item.Product.Id,
                    Name = item.Product.Name,
                    Description = item.Product.Description,
                    Price = item.Product.Price,
                    OldPrice = item.Product.OldPrice,
                    ImageUrl = item.Product.ImageUrl,
                    Category = item.Product.Category,
                    Stock = item.Product.Stock,
                    Badge = item.Product.Badge,
                    Rating = item.Product.Rating
                } : null,
                Quantity = item.Quantity,
            };
        }
    }
}
