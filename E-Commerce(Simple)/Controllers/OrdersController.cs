using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_Commerce_Simple_.Data;
using E_Commerce_Simple_.Models;
using E_Commerce_Simple_.Interfaces;
using E_Commerce_Simple_.DTOs;

namespace E_Commerce_Simple_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService _orderService)
        {
            this._orderService = _orderService;
        }
        /// <summary>
        /// GET: api/Orders/{userId}
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetOrders(string userId)
        {
            var orders = await _orderService.GetUserOrders(userId);
            return Ok(orders);
        }
        /// <summary>
        /// POST: api/Orders
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<OrderDTO>> CreateOrder(CreateOrderRequest request)
        {
            var order = await _orderService.CreateOrder(request);
            return CreatedAtAction(nameof(GetOrders), new { userId = order.UserId }, order);
        }
        /// <summary>
        /// GET: api/Orders/order/{id}
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("order/{id}")]
        public async Task<ActionResult<OrderDTO>> GetOrderById(int id)
        {
            try
            {
                var order = await _orderService.GetOrderById(id);
                return Ok(order);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        /// <summary>
        ///  PUT: api/Orders/{id}/status
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string status)
        {
            var result = await _orderService.UpdateOrderStatus(id, status);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}