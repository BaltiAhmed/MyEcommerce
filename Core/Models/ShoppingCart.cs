
namespace Core.Models
{
    public class ShoppingCart : BaseEntity<Guid>
    {
        public int UserId { get; set; }   // référence à User
        public List<CartItem> Items { get; set; } = new();
    }
}
