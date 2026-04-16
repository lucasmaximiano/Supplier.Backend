using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Supplier.Domain.Entities
{
    public class CustomerEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Cpf { get; set; }
        public decimal MaxAmount { get; set; }

        public void DebitTransaction(decimal simulationAmount)
        {
            MaxAmount = MaxAmount - simulationAmount;
        }
    }
}
