namespace Core.Models
{
    public class CartItem : BaseEntity<Guid>
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
