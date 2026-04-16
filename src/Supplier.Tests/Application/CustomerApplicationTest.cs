using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Supplier.Application;
using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Tests.Application
{
    public class CustomerApplicationTest
    {
        private readonly Mock<ICustomerRepository> _customerRepository;
        private readonly Mock<IValidator<CreateCustomerRequest>> _validator;
        private readonly Mock<IMemoryCache> _memoryCache;
        private readonly Mock<ILogger<CustomerApplication>> _logger;

        public CustomerApplicationTest()
        {
            _customerRepository = new Mock<ICustomerRepository>();
            _memoryCache = new Mock<IMemoryCache>();
            _logger = new Mock<ILogger<CustomerApplication>>();
            _validator = new Mock<IValidator<CreateCustomerRequest>>();
        }

        [Fact]
        public async Task Should_CreateAsync_UserNotFound_Returns_Error()
        {
            // Arrange
            CreateCustomerRequest request = new()
            {
                Name = "teste",
                Cpf = "38806343828",
                MaxAmount = 1000
            };

            CustomerEntity customer = new()
            {
                Id = Guid.NewGuid(),
                Name = "teste",
                Cpf = "38806343828",
                MaxAmount = 1000
            };

            _customerRepository.Setup(x => x.GetCustomerByCpfAsync(request.Cpf, It.IsAny<CancellationToken>()))
                .ReturnsAsync(customer);

            // Act
            CustomerApplication application = new(_customerRepository.Object, _validator.Object, _memoryCache.Object, _logger.Object);

            bool result = await application.CreateAsync(request, default);

            // Assert
            Assert.False(result);

            _customerRepository.Verify(x => x.GetCustomerByCpfAsync(request.Cpf, It.IsAny<CancellationToken>()), Times.Once);

            _customerRepository.Verify(x => x.CreateAsync(It.IsAny<CustomerEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        }


        [Fact]
        public async Task Should_CreateAsync_UserNotFound_Returns_Success()
        {
            // Arrange
            CreateCustomerRequest request = new()
            {
                Name = "teste",
                Cpf = "38806343828",
                MaxAmount = 1000
            };

            // Act
            CustomerApplication application = new(_customerRepository.Object, _validator.Object, _memoryCache.Object, _logger.Object);

            bool result = await application.CreateAsync(request, default);

            // Assert
            Assert.True(result);

            _customerRepository.Verify(x => x.GetCustomerByCpfAsync(request.Cpf, It.IsAny<CancellationToken>()), Times.Once);

            _customerRepository.Verify(x => x.CreateAsync(It.IsAny<CustomerEntity>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Should_GetAllAsync_Returns_Success()
        {
            // Arrange
            IEnumerable<CustomerEntity> customers =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "teste",
                    Cpf = "38806343828",
                    MaxAmount = 1000
                }
            ];

            _customerRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(customers);

            var memoryCache = new MemoryCache(new MemoryCacheOptions());

            CustomerApplication application = new(_customerRepository.Object, _validator.Object, memoryCache, _logger.Object);

            // Act
            var result = await application.GetAllAsync(default);

            // Assert
            Assert.NotNull(result);

            _customerRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
