using E_Commerce_Simple_.DTOs;

namespace E_Commerce_Simple_.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDTO>> GetUserOrders(string userId);
        Task<OrderDTO> GetOrderById(int id);
        Task<OrderDTO> CreateOrder(CreateOrderRequest request);
        Task<bool> UpdateOrderStatus(int id, string status);
    }
}
