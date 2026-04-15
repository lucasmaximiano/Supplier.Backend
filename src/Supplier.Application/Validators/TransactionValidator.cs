using FluentValidation;
using Supplier.Application.DTOs.Request;

namespace Supplier.Application.Validators
{
    public class TransactionValidator : AbstractValidator<TransactionRequest>
    {
        public TransactionValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("CustomerId is required");

            RuleFor(x => x.SimulationAmount)
                .GreaterThan(0).WithMessage("SimulationAmount must be greater than zero");
        }
    }
}
