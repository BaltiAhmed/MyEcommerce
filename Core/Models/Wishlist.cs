
namespace Core.Models
{
    public class Wishlist : BaseEntity<Guid>
    {
        public int UserId { get; set; }   // référence à User
        public List<int> ProductIds { get; set; } = new();
    }
}
