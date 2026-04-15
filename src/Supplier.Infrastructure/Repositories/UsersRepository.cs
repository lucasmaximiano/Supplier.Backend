using MongoDB.Driver;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Infrastructure.Repositories
{
    public class UsersRepository(IMongoDatabase database) : IUsersRepository
    {
        private readonly IMongoCollection<UserEntity> _collection = database.GetCollection<UserEntity>("users");

        public async Task<UserEntity?> GetUserByEmailAsync(
            string email,
            CancellationToken cancellationToken)
        {
            return await _collection
                .Find(x => x.Email == email)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task CreateUserAsync(
            UserEntity userEntity, 
            CancellationToken cancellationToken)
        {
            await _collection.InsertOneAsync(userEntity, cancellationToken: cancellationToken);
        }
    }
}
