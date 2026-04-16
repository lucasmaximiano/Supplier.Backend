using Supplier.Domain.IntegrationEvents;

namespace Supplier.Domain.Interfaces
{
    public interface IMessageProducer
    {
        Task PublishAsync(TransactionIntegrationEvent message, CancellationToken cancellationToken);
    }
}
