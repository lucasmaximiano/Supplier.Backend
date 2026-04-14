using FluentValidation;
using Supplier.Application.DTOs;
using Supplier.Application.Interfaces;
using Supplier.Application.Validators;

namespace Supplier.Application
{
    public class AuthApplication : IAuthApplication
    {
        private readonly IValidator<AuthRequest> _validator;

        public AuthApplication(IValidator<AuthRequest> validator)
        {
            _validator = validator;
        }

        public async Task<string> LoginAsync(AuthRequest request)
        {
            await _validator.ValidateAndThrowAsync(request);

            return string.Empty;
        }
    }
}
