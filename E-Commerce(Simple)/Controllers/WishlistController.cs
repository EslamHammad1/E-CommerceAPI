using E_Commerce_Simple_.DTOs;
using E_Commerce_Simple_.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Simple_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;
        public WishlistController(IWishlistService _wishlistService)
        {
           this._wishlistService = _wishlistService;
        }
        [HttpGet("{userId}")]
        public async Task<ActionResult<List<WishlistItemDTO>>> GetWishlist(string userId)
        {
            var wishlist = await _wishlistService.GetWishlist(userId);
            return Ok(wishlist);
        }
        [HttpGet("check/{userId}/{productId}")]
        public async Task<ActionResult<bool>> IsInWishlist(string userId, int productId)
        {
            var isInWishlist = await _wishlistService.IsInWishlist(userId, productId);
            return Ok(isInWishlist);
        }
        [HttpPost]
        public async Task<ActionResult<WishlistItemDTO>> AddToWishlist([FromBody] AddToWishlistRequest request)
        {
            try
            {
                var item = await _wishlistService.AddToWishlist(request);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromWishlist(int id)
        {
            var result = await _wishlistService.RemoveFromWishlist(id);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

    }
}
