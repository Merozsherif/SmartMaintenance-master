using FluentValidation;
using SM.Application.DTOs.Customers;

namespace SM.Application.Validators.Customers;

public class CustomerFilterRequestValidator : AbstractValidator<CustomerFilterRequest>
{
      public CustomerFilterRequestValidator()
      {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Page number must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.CreatedTo)
                .GreaterThanOrEqualTo(x => x.CreatedFrom)
                .When(x => x.CreatedFrom.HasValue && x.CreatedTo.HasValue)
                .WithMessage("CreatedTo must be greater than or equal to CreatedFrom.");
      }
}