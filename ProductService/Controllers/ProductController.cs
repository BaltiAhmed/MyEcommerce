using Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Interfaces;
using ProductService.Services;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _repo;
        private readonly KafkaProducerService _kafka;

        public ProductController(IProductRepository repo, KafkaProducerService kafka)
        {
            _repo = repo;
            _kafka = kafka;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repo.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            product.Id = Guid.NewGuid();
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;

            await _repo.AddAsync(product);
            await _repo.SaveChangesAsync();

            await _kafka.PublishAsync(new { Event = "ProductCreated", ProductId = product.Id });

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, Product updated)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            existing.Name = updated.Name;
            existing.Description = updated.Description;
            existing.Price = updated.Price;
            existing.UpdatedAt = DateTime.UtcNow;

            _repo.Update(existing);
            await _repo.SaveChangesAsync();

            await _kafka.PublishAsync(new { Event = "ProductUpdated", ProductId = id });

            return Ok(existing);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            _repo.Delete(product);
            await _repo.SaveChangesAsync();

            await _kafka.PublishAsync(new { Event = "ProductDeleted", ProductId = id });

            return NoContent();
        }
    }
}
