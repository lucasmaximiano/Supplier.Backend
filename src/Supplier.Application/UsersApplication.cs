using FluentValidation;
using Microsoft.Extensions.Logging;
using Supplier.Application.DTOs;
using Supplier.Application.Interfaces;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Application
{
    public class UsersApplication(
        IValidator<CreateUserRequest> validator,
        IUsersRepository usersRepository,
        ILogger<UsersApplication> logger) : IUsersApplication
    {
        private readonly IValidator<CreateUserRequest> _validator = validator;
        private readonly IUsersRepository _usersRepository = usersRepository;
        private readonly ILogger<UsersApplication> _logger = logger;

        public async Task<bool> CreateAsync(
            CreateUserRequest request, 
            CancellationToken cancellationToken)
        {
            _logger.LogInformation("Iniciando criação de usuário com email {Email}", request.Email);

            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            UserEntity? userExists = await _usersRepository.GetUserByEmailAsync(request.Email, cancellationToken);

            if (userExists is not null)
            {
                _logger.LogWarning("Usuário já existe para o email {Email}", request.Email);
                return false;
            }

            UserEntity newUser = new()
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            await _usersRepository.CreateUserAsync(newUser, cancellationToken);

            _logger.LogInformation("Usuário criado com sucesso: {UserId}", newUser.Id);

            return true;
        }
    }
}
