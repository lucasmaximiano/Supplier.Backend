using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;
using Supplier.Application.Interfaces;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Application;

public class CustomerApplication(
    ICustomerRepository customerRepository,
    IValidator<CreateCustomerRequest> validator,
    IMemoryCache cache,
    ILogger<CustomerApplication> logger) : ICustomerApplication
{
    private readonly ICustomerRepository _customerRepository = customerRepository;
    private readonly IValidator<CreateCustomerRequest> _validator = validator;
    private readonly IMemoryCache _cache = cache;
    private readonly ILogger<CustomerApplication> _logger = logger;

    private const string CACHE_KEY = "CUSTOMERS_ALL";

    public async Task<bool> CreateAsync(
        CreateCustomerRequest request, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando criação de cliente com CPF {Cpf}", request.Cpf);

        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        CustomerEntity? customerExists = await _customerRepository
            .GetCustomerByCpfAsync(request.Cpf, cancellationToken);

        if (customerExists is not null)
        {
            _logger.LogWarning("CPF já cadastrado {Cpf}", request.Cpf);
            return false;
        }

        var customer = new CustomerEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Cpf = request.Cpf,
            MaxAmount = request.MaxAmount
        };

        await _customerRepository.CreateAsync(customer, cancellationToken);

        _cache.Remove(CACHE_KEY);

        _logger.LogInformation("Cliente criado {CustomerId}", customer.Id);

        return true;
    }

    public async Task<IEnumerable<CustomerReponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(CACHE_KEY, out List<CustomerReponse>? cachedCustomers))
            return cachedCustomers!;

        _logger.LogInformation("Cache miss - buscando clientes no banco");

        IEnumerable<CustomerEntity> customers = await _customerRepository.GetAllAsync(cancellationToken);

        IEnumerable<CustomerReponse> result = [.. customers.Select(c => new CustomerReponse
        {
            Id = c.Id,
            Name = c.Name,
            Cpf = c.Cpf,
            MaxAmount = c.MaxAmount
        })];

        MemoryCacheEntryOptions cacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
        };

        _cache.Set(CACHE_KEY, result, cacheOptions);

        _logger.LogInformation("Clientes armazenados no cache por 10 minutos");

        return result;
    }
}