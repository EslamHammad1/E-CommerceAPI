using E_Commerce_Simple_.DTOs;
using System.Threading.Tasks;

namespace E_Commerce_Simple_.Interfaces
{
    public interface ICartService
    {
        Task<List<CartItemDTO>> GetCart(string userId);
        Task<CartItemDTO> AddToCart(AddToCartRequest request);
        Task<bool> RemoveFromCart(int id);
        Task<bool> ClearCart(string userId); 
    }
}
