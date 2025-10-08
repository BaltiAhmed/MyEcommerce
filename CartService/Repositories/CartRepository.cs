using CartService.Data;
using CartService.Interfaces;
using CartService.Models;
using MongoDB.Driver;

namespace CartService.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly MongoDbContext _context;

        public CartRepository(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetByUserIdAsync(Guid userId)
        {
            return await _context.Carts.Find(c => c.UserId == userId).FirstOrDefaultAsync();
        }

        public async Task AddOrUpdateAsync(Cart cart)
        {
            await _context.Carts.ReplaceOneAsync(
                c => c.UserId == cart.UserId,
                cart,
                new ReplaceOptions { IsUpsert = true });
        }

        public async Task DeleteAsync(Guid userId)
        {
            await _context.Carts.DeleteOneAsync(c => c.UserId == userId);
        }
    }
}
