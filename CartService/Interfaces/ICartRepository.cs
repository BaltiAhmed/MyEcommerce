using CartService.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CartService.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(Guid userId);
        Task AddOrUpdateAsync(Cart cart);
        Task DeleteAsync(Guid userId);
    }
}
