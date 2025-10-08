using WishlistService.Data;
using WishlistService.Interfaces;
using WishlistService.Models;
using MongoDB.Driver;

namespace WishlistService.Repositories
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly MongoDbContext _context;

        public WishlistRepository(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<Wishlist?> GetByUserIdAsync(Guid userId)
        {
            return await _context.Wishlists.Find(w => w.UserId == userId).FirstOrDefaultAsync();
        }

        public async Task AddOrUpdateAsync(Wishlist wishlist)
        {
            await _context.Wishlists.ReplaceOneAsync(
                w => w.UserId == wishlist.UserId,
                wishlist,
                new ReplaceOptions { IsUpsert = true });
        }

        public async Task DeleteAsync(Guid userId)
        {
            await _context.Wishlists.DeleteOneAsync(w => w.UserId == userId);
        }
    }
}
