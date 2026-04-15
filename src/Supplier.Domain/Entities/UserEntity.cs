using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Supplier.Domain.Entities
{
    public class UserEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
