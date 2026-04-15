
using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;
using Supplier.Domain.Entities;

namespace Supplier.Application.Interfaces
{
    public interface ICustomerApplication
    {
        Task<IEnumerable<CustomerReponse>> GetAllAsync(CancellationToken cancellationToken);
        Task<bool> CreateAsync(CreateCustomerRequest customer, CancellationToken cancellationToken);
    }
}
