using MongoDB.Driver;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Infrastructure.Repositories
{
    public class CustomerRepository(IMongoDatabase database) : ICustomerRepository
    {
        private readonly IMongoCollection<CustomerEntity> _collection = database.GetCollection<CustomerEntity>("customers");

        public async Task<CustomerEntity?> GetCustomerByIdAsync(
            Guid id, 
            CancellationToken cancellationToken)
        {
            return await _collection
             .Find(x => x.Id == id)
             .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<CustomerEntity?> GetCustomerByCpfAsync(
            string cpf, 
            CancellationToken cancellationToken)
        {
            return await _collection
             .Find(x => x.Cpf == cpf)
             .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IEnumerable<CustomerEntity>> GetAllAsync(
           CancellationToken cancellationToken)
        {
            return await _collection
                .Find(_ => true)
                .ToListAsync(cancellationToken);
        }

        public async Task CreateAsync(
            CustomerEntity customer, 
            CancellationToken cancellationToken)
        {
            await _collection.InsertOneAsync(customer, cancellationToken: cancellationToken);
        }

        public async Task UpdateAsync(
            CustomerEntity customer, 
            CancellationToken cancellationToken)
        {
             await _collection.ReplaceOneAsync(
                x => x.Id == customer.Id,
                customer,
                cancellationToken: cancellationToken);
        }
    }
}
