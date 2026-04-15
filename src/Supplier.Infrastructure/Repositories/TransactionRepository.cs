using MongoDB.Driver;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Infrastructure.Repositories
{
    public class TransactionRepository(IMongoDatabase database) : ITransactionRepository
    {
        private readonly IMongoCollection<TransactionEntity> _collection = database.GetCollection<TransactionEntity>("transactions");

        public async Task CreateTransacitonAsync(
            TransactionEntity transaction, 
            CancellationToken cancellationToken)
        {
            await _collection.InsertOneAsync(transaction, cancellationToken: cancellationToken);
        }
    }
}
