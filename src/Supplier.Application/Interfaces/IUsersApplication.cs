using Supplier.Application.DTOs;

namespace Supplier.Application.Interfaces
{
    public interface IUsersApplication
    {
        Task<bool> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);
    }
}
