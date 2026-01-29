using E_Commerce_Simple_.Data;
using E_Commerce_Simple_.DTOs;
using E_Commerce_Simple_.Interfaces;
using E_Commerce_Simple_.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Simple_.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly ApplicationDbContext _context;
        public WishlistService(ApplicationDbContext _context)
        {
            this._context = _context;
        }
        /// <summary>
        /// Add item to wishlist
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<WishlistItemDTO> AddToWishlist(AddToWishlistRequest request)
        {
            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null)
            {
                throw new Exception("Product not found");
            }
            var existing = await _context.Wishlists
                .FirstOrDefaultAsync(w =>
                w.UserId == request.UserId &&
                w.ProductId == request.ProductId);
            if (existing != null)
            {
                throw new Exception("Product already in wishlist");
            }
            var wishlistItem = new Wishlist
            {
                UserId = request.UserId,
                ProductId = request.ProductId,
                AddedAt = DateTime.Now
            };
            _context.Wishlists.Add(wishlistItem);
            await _context.SaveChangesAsync();
            wishlistItem.Product = product;
            return MapToDTO(wishlistItem);
        }
        /// <summary>
        /// Get wishlist items for a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<WishlistItemDTO>> GetWishlist(string userId)
        {
            var items = await _context.Wishlists
                .Include(w => w.Product)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();
            return items.Select(MapToDTO).ToList();
        }
        public async Task<bool> IsInWishlist(string userId, int productId)
        {
            return await _context.Wishlists
                .AnyAsync(w =>
                w.UserId == userId &&
                w.ProductId == productId);
        }

        public async Task<bool> RemoveFromWishlist(int id)
        {
            var item = await _context.Wishlists.FindAsync(id);
            if (item == null)
            {
                return false;
            }
            _context.Wishlists.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
        private WishlistItemDTO MapToDTO(Wishlist item)
        {
            return new WishlistItemDTO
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
                AddedAt = item.AddedAt
            };
        }
    }
}
