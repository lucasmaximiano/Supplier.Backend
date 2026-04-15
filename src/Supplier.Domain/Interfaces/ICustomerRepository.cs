using Supplier.Domain.Entities;

namespace Supplier.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task<CustomerEntity?> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<CustomerEntity?> GetCustomerByCpfAsync(string cpf, CancellationToken cancellationToken);
        Task<IEnumerable<CustomerEntity>> GetAllAsync(CancellationToken cancellationToken);
        Task CreateAsync(CustomerEntity customer, CancellationToken cancellationToken);
        Task UpdateAsync(CustomerEntity customer, CancellationToken cancellationToken);
    }
}
