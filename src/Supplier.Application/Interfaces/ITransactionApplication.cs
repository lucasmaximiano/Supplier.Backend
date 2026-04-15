using Supplier.Application.DTOs.Request;

namespace Supplier.Application.Interfaces
{
    public interface ITransactionApplication
    {
        Task<Guid?> CreateAsync(TransactionRequest request, CancellationToken cancellationToken);
    }
}
