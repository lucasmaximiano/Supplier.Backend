using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Supplier.Domain.Entities
{
    public class TransactionEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }
        [BsonRepresentation(BsonType.String)]
        public Guid CustomerId { get; set; }
        public decimal SimulationAmount { get; set; }
    }
}
