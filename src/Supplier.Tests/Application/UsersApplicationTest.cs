using FluentValidation;
using Microsoft.Extensions.Logging;
using Moq;
using Supplier.Application;
using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;
using Supplier.Domain.Entities;
using Supplier.Domain.Interfaces;

namespace Supplier.Tests.Application
{
    public class UsersApplicationTest
    {
        private readonly Mock<IUsersRepository> _usersRepository;
        private readonly Mock<ILogger<UsersApplication>> _logger;
        private readonly Mock<IValidator<CreateUserRequest>> _validator;

        public UsersApplicationTest()
        {
            _usersRepository = new Mock<IUsersRepository>();
            _logger = new Mock<ILogger<UsersApplication>>();
            _validator = new Mock<IValidator<CreateUserRequest>>();
        }

        [Fact]
        public async Task Should_LoginAsync_UserExists_Returns_Success()
        {
            // Arrange
            CreateUserRequest request = new()
            {
                Email = "lucas.maximiano@gmail.com",
                Password = "221122"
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

            // Act
            UsersApplication application = new(_validator.Object, _usersRepository.Object, _logger.Object);

            bool? result = await application.CreateAsync(request, CancellationToken.None);

            // Assert
            Assert.False(result);

            _usersRepository.Verify(x => x.GetUserByEmailAsync(request.Email, It.IsAny<CancellationToken>()), Times.Once);

            _usersRepository.Verify(x => x.CreateUserAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Should_LoginAsync_UserNotFound_Returns_Success()
        {
            // Arrange
            CreateUserRequest request = new()
            {
                Email = "lucas.maximiano@gmail.com",
                Password = "221122"
            };

            // Act
            UsersApplication application = new(_validator.Object, _usersRepository.Object, _logger.Object);

            bool? result = await application.CreateAsync(request, CancellationToken.None);

            // Assert
            Assert.True(result);

            _usersRepository.Verify(x => x.GetUserByEmailAsync(request.Email, It.IsAny<CancellationToken>()), Times.Once);

            _usersRepository.Verify(x => x.CreateUserAsync(It.IsAny<UserEntity>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
