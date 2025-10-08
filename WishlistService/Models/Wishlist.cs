using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WishlistService.Models
{
    public class Wishlist
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public Guid UserId { get; set; }
        public List<WishlistItem> Items { get; set; } = new();
    }

    public class WishlistItem
    {
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal Price { get; set; }
    }
}
