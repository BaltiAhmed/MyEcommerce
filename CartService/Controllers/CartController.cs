using CartService.Interfaces;
using CartService.Models;
using CartService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _repository;
        private readonly JwtService _jwt;
        private readonly KafkaProducerService _kafka;

        public CartController(ICartRepository repository, JwtService jwt, KafkaProducerService kafka)
        {
            _repository = repository;
            _jwt = jwt;
            _kafka = kafka;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = _jwt.GetUserIdFromToken(HttpContext);
            if (userId == null)
                return Unauthorized();

            var cart = await _repository.GetByUserIdAsync(userId.Value);
            return Ok(cart ?? new Cart { UserId = userId.Value });
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddItem(CartItem item)
        {
            var userId = _jwt.GetUserIdFromToken(HttpContext);
            if (userId == null)
                return Unauthorized();

            var cart = await _repository.GetByUserIdAsync(userId.Value) ?? new Cart { UserId = userId.Value };
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);

            if (existingItem != null)
                existingItem.Quantity += item.Quantity;
            else
                cart.Items.Add(item);

            await _repository.AddOrUpdateAsync(cart);
            await _kafka.PublishAsync(new { Event = "CartUpdated", UserId = userId, cart.Items });

            return Ok(cart);
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = _jwt.GetUserIdFromToken(HttpContext);
            if (userId == null)
                return Unauthorized();

            await _repository.DeleteAsync(userId.Value);
            await _kafka.PublishAsync(new { Event = "CartCleared", UserId = userId });

            return NoContent();
        }
    }
}
