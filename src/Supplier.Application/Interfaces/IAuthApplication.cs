using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;

namespace Supplier.Application.Interfaces
{
    public interface IAuthApplication
    {
        Task<AccessTokenResponse?> LoginAsync(AuthRequest request, CancellationToken cancellationToken);
    }
}
