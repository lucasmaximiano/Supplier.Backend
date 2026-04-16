
using FluentValidation;
using Microsoft.Extensions.Logging;
using Moq;
using Supplier.Application;
using Supplier.Application.DTOs.Request;
using Supplier.Domain.Entities;
using Supplier.Domain.IntegrationEvents;
using Supplier.Domain.Interfaces;

namespace Supplier.Tests.Application
{
    public class TransactionApplicationTest
    {
        private readonly Mock<ITransactionRepository> _transactionRepository;
        private readonly Mock<ICustomerRepository> _customerRepository;
        private readonly Mock<IMessageProducer> _messageProducer;
        private readonly Mock<IValidator<TransactionRequest>> _validator;
        private readonly Mock<ILogger<TransactionApplication>> _logger;

        public TransactionApplicationTest()
        {
            _transactionRepository = new Mock<ITransactionRepository>();
            _customerRepository = new Mock<ICustomerRepository>();
            _messageProducer = new Mock<IMessageProducer>();
            _validator = new Mock<IValidator<TransactionRequest>>();
            _logger = new Mock<ILogger<TransactionApplication>>();
        }

        [Fact]
        public async Task Should_CreateAsync_CustomerNotFound_Returns_Success()
        {
            // Arrange
            var request = new TransactionRequest
            {
                CustomerId = Guid.NewGuid(),
                SimulationAmount = 500
            };

            _validator.Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
              .ReturnsAsync(new FluentValidation.Results.ValidationResult());


            TransactionApplication application = new(_transactionRepository.Object, _customerRepository.Object, _messageProducer.Object,
                _validator.Object, _logger.Object);

            // Act
            Guid? result = await application.CreateAsync(request, CancellationToken.None);

            // Assert
            Assert.Null(result);

            _customerRepository.Verify(x => x.GetCustomerByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);

            _transactionRepository.Verify(x => x.CreateTransacitonAsync(It.IsAny<TransactionEntity>(), It.IsAny<CancellationToken>()), Times.Never);

            _customerRepository.Verify(x => x.UpdateAsync(It.IsAny<CustomerEntity>(), It.IsAny<CancellationToken>()), Times.Never);

            _messageProducer.Verify(x => x.PublishAsync(It.IsAny<TransactionIntegrationEvent>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Should_CreateAsync_SimulationAmountGreaterThanMaxAmount_Returns_Success()
        {
            // Arrange
            var request = new TransactionRequest
            {
                CustomerId = Guid.NewGuid(),
                SimulationAmount = 1500
            };

            var customer = new CustomerEntity
            {
                Id = Guid.NewGuid(),
                Name = "LUCAS",
                Cpf = "3880743212399",
                MaxAmount = 1000
            };

            _validator.Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
              .ReturnsAsync(new FluentValidation.Results.ValidationResult());

            _customerRepository.Setup(x => x.GetCustomerByIdAsync(request.CustomerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(customer);

            TransactionApplication application = new(_transactionRepository.Object, _customerRepository.Object, _messageProducer.Object,
                _validator.Object, _logger.Object);

            // Act
            Guid? result = await application.CreateAsync(request, CancellationToken.None);

            // Assert
            Assert.Null(result);

            _customerRepository.Verify(x => x.GetCustomerByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);

            _transactionRepository.Verify(x => x.CreateTransacitonAsync(It.IsAny<TransactionEntity>(), It.IsAny<CancellationToken>()), Times.Never);

            _customerRepository.Verify(x => x.UpdateAsync(It.IsAny<CustomerEntity>(), It.IsAny<CancellationToken>()), Times.Never);

            _messageProducer.Verify(x => x.PublishAsync(It.IsAny<TransactionIntegrationEvent>(), It.IsAny<CancellationToken>()), Times.Never);
        }


        [Fact]
        public async Task Should_CreateAsync_Returns_Success()
        {
            // Arrange
            var request = new TransactionRequest
            {
                CustomerId = Guid.NewGuid(),
                SimulationAmount = 500
            };

            var customer = new CustomerEntity
            {
                Id = Guid.NewGuid(),
                Name = "LUCAS",
                Cpf = "3880743212399",
                MaxAmount = 1000
            };

            _validator.Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
              .ReturnsAsync(new FluentValidation.Results.ValidationResult());

            _customerRepository.Setup(x => x.GetCustomerByIdAsync(request.CustomerId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(customer);

            TransactionApplication application = new(_transactionRepository.Object, _customerRepository.Object, _messageProducer.Object,
                _validator.Object, _logger.Object);

            // Act
            Guid? result = await application.CreateAsync(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);

            _customerRepository.Verify(x => x.GetCustomerByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);

            _transactionRepository.Verify(x => x.CreateTransacitonAsync(It.IsAny<TransactionEntity>(), It.IsAny<CancellationToken>()), Times.Once);

            _customerRepository.Verify(x => x.UpdateAsync(customer, It.IsAny<CancellationToken>()), Times.Once);

            _messageProducer.Verify(x => x.PublishAsync(It.IsAny<TransactionIntegrationEvent>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
