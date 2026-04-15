using Supplier.Domain.Entities;

namespace Supplier.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task<CustomerEntity?> GetCustomerByCpfAsync(string cpf, CancellationToken cancellationToken);
        Task<IEnumerable<CustomerEntity>> GetAllAsync(CancellationToken cancellationToken);
        Task CreateAsync(CustomerEntity customer, CancellationToken cancellationToken);
    }
}
