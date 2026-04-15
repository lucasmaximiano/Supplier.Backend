using FluentValidation;
using Supplier.Application.DTOs;

namespace Supplier.Application.Validators
{
    public class CreateCustomerValidator : AbstractValidator<CreateCustomerRequest>
    {
        public CreateCustomerValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(100).WithMessage("Name must have a maximum of 100 characters");

            RuleFor(x => x.Cpf)
                .NotEmpty().WithMessage("Cpf is required")
                .Length(11).WithMessage("Cpf must have 11 digits");

            RuleFor(x => x.MaxAmount)
               .GreaterThanOrEqualTo(0)
               .WithMessage("MaxAmount cannot be negative");
        }
    }
}
