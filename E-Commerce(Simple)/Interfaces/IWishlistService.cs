using E_Commerce_Simple_.DTOs;

namespace E_Commerce_Simple_.Interfaces
{
    public interface IWishlistService
    {
        Task<List<WishlistItemDTO>> GetWishlist(string userId);
        Task<WishlistItemDTO> AddToWishlist(AddToWishlistRequest request);
        Task<bool> RemoveFromWishlist(int id);
        Task<bool> IsInWishlist(string userId, int productId);
    }
}
