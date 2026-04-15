using Supplier.Domain.Entities;

namespace Supplier.Domain.Interfaces
{
    public interface ITransactionRepository
    {
        Task CreateTransacitonAsync(TransactionEntity transaction, CancellationToken cancellationToken);
    }
}
