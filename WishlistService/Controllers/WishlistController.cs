using WishlistService.Interfaces;
using WishlistService.Models;
using WishlistService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WishlistService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistRepository _repo;
        private readonly JwtService _jwt;
        private readonly KafkaProducerService _kafka;

        public WishlistController(IWishlistRepository repo, JwtService jwt, KafkaProducerService kafka)
        {
            _repo = repo;
            _jwt = jwt;
            _kafka = kafka;
        }

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = _jwt.GetUserIdFromToken(HttpContext);
            if (userId == null) return Unauthorized();

            var wishlist = await _repo.GetByUserIdAsync(userId.Value);
            return Ok(wishlist ?? new Wishlist { UserId = userId.Value });
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddItem(WishlistItem item)
        {
            var userId = _jwt.GetUserIdFromToken(HttpContext);
            if (userId == null) return Unauthorized();

            var wishlist = await _repo.GetByUserIdAsync(userId.Value) ?? new Wishlist { UserId = userId.Value };

            if (!wishlist.Items.Any(i => i.ProductId == item.ProductId))
                wishlist.Items.Add(item);

            await _repo.AddOrUpdateAsync(wishlist);
            await _kafka.PublishAsync(new { Event = "WishlistUpdated", UserId = userId, wishlist.Items });

            return Ok(wishlist);
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearWishlist()
        {
            var userId = _jwt.GetUserIdFromToken(HttpContext);
            if (userId == null) return Unauthorized();

            await _repo.DeleteAsync(userId.Value);
            await _kafka.PublishAsync(new { Event = "WishlistCleared", UserId = userId });

            return NoContent();
        }
    }
}
