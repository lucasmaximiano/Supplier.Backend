using Supplier.Domain.Entities;

namespace Supplier.Domain.Interfaces
{
    public interface IUsersRepository
    {
        Task<UserEntity?> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
        Task CreateUserAsync(UserEntity userEntity, CancellationToken cancellationToken);
    }
}
