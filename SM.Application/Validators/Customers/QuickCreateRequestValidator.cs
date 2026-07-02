using FluentValidation;
using SM.Application.DTOs.Customers;

namespace SM.Application.Validators.Customers;

public class QuickCreateRequestValidator : AbstractValidator<QuickCreateRequest>
{
      public QuickCreateRequestValidator()
      {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(150);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(300);
      }
}