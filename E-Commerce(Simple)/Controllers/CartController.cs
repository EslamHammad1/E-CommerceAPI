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
    public class CartController : ControllerBase
    {
        /// <summary>
        /// The cart service to handle cart operations.
        /// </summary>
        private readonly ICartService _cartService;
        /// <summary>
        ///     Constructor for CartController.
        /// </summary>
        /// <param name="_cartService"></param>
        public CartController(ICartService _cartService)
        {
           this._cartService = _cartService;
        }
        /// <summary>
        /// GET: api/Cart/{userId}
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<CartItemDTO>>> GetCart(string userId)
        {
           var cart = await _cartService.GetCart(userId);
            return Ok(cart);
        }
        /// <summary>
        /// POST: api/Cart
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<CartItemDTO>> AddToCart([FromBody] AddToCartRequest request)
        {
            try
            {
                var item = await _cartService.AddToCart(request);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// DELETE: api/Cart/{id}
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
               var result = await _cartService.RemoveFromCart(id);
                if (!result)
                {
                return NotFound();
                }
            return NoContent();
        }
        /// <summary>
        /// DELETE: api/Cart/clear/{userId}
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpDelete("clear/{userId}")]
        public async Task<IActionResult> ClearCart(string userId)
        {
            await _cartService.ClearCart(userId);
            return NoContent();
        }
    }
}