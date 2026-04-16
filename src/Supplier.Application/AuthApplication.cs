using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;
using Supplier.Application.Interfaces;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Supplier.Application;

public class AuthApplication(
    IValidator<AuthRequest> validator,
    IUsersRepository usersRepository,
    IConfiguration configuration,
    ILogger<AuthApplication> logger) : IAuthApplication
{
    private readonly IValidator<AuthRequest> _validator = validator;
    private readonly IUsersRepository _usersRepository = usersRepository;
    private readonly IConfiguration _configuration = configuration;
    private readonly ILogger<AuthApplication> _logger = logger;

    public async Task<AccessTokenResponse?> LoginAsync(
        AuthRequest request, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando login para o email {Email}", request.Email);

        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        UserEntity? user = await _usersRepository
            .GetUserByEmailAsync(request.Email, cancellationToken);

        if (user is null)
        {
            _logger.LogWarning("Login falhou: usuário não encontrado para o email {Email}", request.Email);
            return null;
        }

        bool isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);

        if (!isValid)
        {
            _logger.LogWarning("Login falhou: senha inválida para o email {Email}", request.Email);
            return null;
        }

        string? token = GenerateToken(user);

        _logger.LogInformation("Login realizado com sucesso para o usuário {UserId}", user.Id);

        return new AccessTokenResponse { Token = token };
    }

    private string GenerateToken(
        UserEntity user)
    {
        _logger.LogDebug("Gerando token para o usuário {UserId}", user.Id);

        byte[]? key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        SigningCredentials credentials = new(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256);

        DateTime expires = DateTime.UtcNow.AddHours(1);

        JwtSecurityToken token = new(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        _logger.LogDebug("Token gerado para {UserId} com expiração em {Expiration}", user.Id, expires);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}