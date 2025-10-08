using WishlistService.Models;
using System.Threading.Tasks;

namespace WishlistService.Interfaces
{
    public interface IWishlistRepository
    {
        Task<Wishlist?> GetByUserIdAsync(Guid userId);
        Task AddOrUpdateAsync(Wishlist wishlist);
        Task DeleteAsync(Guid userId);
    }
}
