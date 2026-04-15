using FluentValidation;
using Microsoft.Extensions.Logging;
using Supplier.Application.DTOs.Request;
using Supplier.Application.Interfaces;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Application
{
    public class TransactionApplication(
        ITransactionRepository transactionRepository,
        ICustomerRepository customerRepository,
        IValidator<TransactionRequest> validator,
        ILogger<TransactionApplication> logger) : ITransactionApplication
    {
        private readonly ITransactionRepository _transactionRepository = transactionRepository;
        private readonly ICustomerRepository _customerRepository = customerRepository;
        private readonly IValidator<TransactionRequest> _validator = validator;
        private readonly ILogger<TransactionApplication> _logger = logger;

        public async Task<Guid?> CreateAsync(TransactionRequest request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            CustomerEntity? customer = await _customerRepository.GetCustomerByIdAsync(request.CustomerId, cancellationToken);

            if(customer is null)
            {
                _logger.LogWarning("Cliente não encontrado Id {Id}", request.CustomerId);
                return default;
            }

            if(request.SimulationAmount > customer.MaxAmount)
            {
                _logger.LogWarning("Valor solicitado superior ao limite do cliente Id {Id}", request.CustomerId);
                return default;
            }

            TransactionEntity newTransaction = new()
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                SimulationAmount = request.SimulationAmount,
            };

            await _transactionRepository.CreateTransacitonAsync(newTransaction, cancellationToken);

            customer.MaxAmount = customer.MaxAmount - request.SimulationAmount;

            await _customerRepository.UpdateAsync(customer, cancellationToken);

            return newTransaction.Id;
        }
    }
}
