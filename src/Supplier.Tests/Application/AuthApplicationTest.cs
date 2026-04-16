using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Supplier.Application;
using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;
using ValidationResult = FluentValidation.Results.ValidationResult;

public class AuthApplicationTest
{
    private const string KEY = "9e3b7c1a5f2d8e4c6a1b0f9d3c7e2a4b8d6f1c3e5a9b0d7c2f4e6a8b1c3d5f7";

    private readonly Mock<IUsersRepository> _usersRepository;
    private readonly Mock<IConfiguration> _configuration;
    private readonly Mock<ILogger<AuthApplication>> _logger;
    private readonly Mock<IValidator<AuthRequest>> _validator;

    public AuthApplicationTest()
    {
        _usersRepository = new Mock<IUsersRepository>();
        _configuration = new Mock<IConfiguration>();
        _logger = new Mock<ILogger<AuthApplication>>();
        _validator = new Mock<IValidator<AuthRequest>>();
    }

    [Fact]
    public async Task Should_LoginAsync_PasswordIncorrect_Returns_Error()
    {
        // Arrange
        AuthRequest request = new()
        {
            Email = "teste@email.com",
            Password = "123451"
        };

        UserEntity user = new()
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            Password = "$2a$11$QwFZ46t0Ne6FhGkb/5jvU.o4J7rlmMhUdJXKikw4hedGbAxzGGzni"
        };

        _usersRepository
            .Setup(x => x.GetUserByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _validator
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        // Act
        AuthApplication application = new(_validator.Object, _usersRepository.Object, _configuration.Object, _logger.Object);

        AccessTokenResponse? result = await application.LoginAsync(request, CancellationToken.None);

        // Assert
        Assert.Null(result);

        _usersRepository.Verify(x => x.GetUserByEmailAsync(request.Email, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_LoginAsync_UserNotFound_Returns_Error()
    {
        // Arrange
        AuthRequest request = new()
        {
            Email = "teste@email.com",
            Password = "123456"
        };

        _validator
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        // Act
        AuthApplication application = new(_validator.Object, _usersRepository.Object, _configuration.Object, _logger.Object);

        AccessTokenResponse? result = await application.LoginAsync(request, CancellationToken.None);

        // Assert
        Assert.Null(result);

        _usersRepository.Verify(x => x.GetUserByEmailAsync(request.Email, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_LoginAsync_Returns_Success()
    {
        // Arrange
        AuthRequest request = new()
        {
            Email = "teste@email.com",
            Password = "123456"
        };

        UserEntity user = new()
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            Password = "$2a$11$QwFZ46t0Ne6FhGkb/5jvU.o4J7rlmMhUdJXKikw4hedGbAxzGGzni"
        };

        _usersRepository
            .Setup(x => x.GetUserByEmailAsync(request.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _validator
            .Setup(x => x.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        _configuration
            .Setup(x => x["Jwt:Key"])
            .Returns(KEY);

        // Act
        AuthApplication application = new(_validator.Object, _usersRepository.Object, _configuration.Object, _logger.Object);

        AccessTokenResponse? result = await application.LoginAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(result);

        _usersRepository.Verify(x => x.GetUserByEmailAsync(request.Email, It.IsAny<CancellationToken>()), Times.Once);
    }
}