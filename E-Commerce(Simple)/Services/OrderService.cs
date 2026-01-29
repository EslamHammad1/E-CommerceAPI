using E_Commerce_Simple_.Data;
using E_Commerce_Simple_.DTOs;
using E_Commerce_Simple_.Interfaces;
using E_Commerce_Simple_.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Simple_.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        public OrderService(ApplicationDbContext _context)
        {
           this._context = _context;
        }
        /// <summary>
        /// Create a new order
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OrderDTO> CreateOrder(CreateOrderRequest request)
        {
            var order = new Order
            {
                UserId = request.UserId,
                Total = request.Total,
                Status = "Pending",
                ShippingAddress = request.ShippingAddress,
                Items = new List<OrderItem>()
            };
            foreach (var item in request.Items)
            {
                var product = await _context.Products
                    .FindAsync(item.ProductId);
                if (product == null) continue;
                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = product.Price
                });
            }
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await _context.Entry(order)
                .Collection(o => o.Items)
                .Query()
                .Include(i => i.Product)
                .LoadAsync();
            return MapToDTO(order);
        }
        /// <summary>
        ///  Get order by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<OrderDTO> GetOrderById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                throw new Exception("Order not found");
            }
            return MapToDTO(order);
        }
        /// <summary>
        /// Get orders for a specific user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<OrderDTO>> GetUserOrders(string userId)
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
            return orders.Select(MapToDTO).ToList();    
        }
        public async Task<bool> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return false;
            }
            order.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
        private OrderDTO MapToDTO(Order order)
        {
            return new OrderDTO
            {
                Id = order.Id,
                UserId = order.UserId,
                Total = order.Total,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                CreatedAt = order.CreatedAt,
               Items = order.Items?.Select(i => new OrderItemDTO
               {
                   Id = i.Id,
                   ProductId = i.ProductId,
                   Quantity = i.Quantity,
                   Product = i.Product != null ? new ProductDTO
                   {
                       Id = i.Product.Id,
                       Name = i.Product.Name,
                       Description = i.Product.Description,
                       Price = i.Product.Price,
                       ImageUrl = i.Product.ImageUrl,
                       Category = i.Product.Category
                   } : null,
                   Price = i.Price
               }).ToList()
            };
        }
    }
}
