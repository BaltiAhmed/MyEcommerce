using WishlistService.Models;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace WishlistService.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDb:ConnectionString"]);
            _database = client.GetDatabase(config["MongoDb:Database"]);
        }

        public IMongoCollection<Wishlist> Wishlists =>
            _database.GetCollection<Wishlist>("Wishlists");
    }
}
