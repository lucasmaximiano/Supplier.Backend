using FluentValidation;
using Supplier.Application.DTOs;
using Supplier.Application.Interfaces;

namespace Supplier.Application
{
    public class UsersApplication : IUsersApplication
    {
        private readonly IValidator<CreateUserRequest> _validator;

        public UsersApplication(IValidator<CreateUserRequest> validator)
        {
            _validator = validator;
        }

        public async Task<bool> CreateAsync(CreateUserRequest request)
        {
            await _validator.ValidateAndThrowAsync(request);

            return true;
        }
    }
}
