using Supplier.Application.DTOs;

namespace Supplier.Application.Interfaces
{
    public interface IAuthApplication
    {
        Task<string> LoginAsync(AuthRequest request);
    }
}
