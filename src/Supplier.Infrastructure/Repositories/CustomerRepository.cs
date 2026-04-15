using MongoDB.Driver;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Supplier.Infrastructure.Repositories
{
    public class CustomerRepository(IMongoDatabase database) : ICustomerRepository
    {
        private readonly IMongoCollection<CustomerEntity> _collection = database.GetCollection<CustomerEntity>("customers");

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
    }
}
