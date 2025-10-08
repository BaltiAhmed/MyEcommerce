using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CartService.Models
{
    public class Cart
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public Guid UserId { get; set; }
        public List<CartItem> Items { get; set; } = new();
    }

    public class CartItem
    {
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
