using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ImplementRabbitMQ.API.Models
{
    public class Products
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public int Amount { get; set; }
    }
}
