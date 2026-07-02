using FluentValidation;
using SM.Application.DTOs.Customers;
using SM.Core.Enums;

namespace SM.Application.Validators.Customers;

public class CustomerRequestValidator : AbstractValidator<CustomerRequest>
{
    public CustomerRequestValidator()
    {
        // Full Name
        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Full name is required.")
            .Length(3, 100)
            .WithMessage("Full name must be between 3 and 100 characters.")
            .When(x => x.FullName != null);

        // Email
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Invalid email format.")
            .When(x => x.Email != null);

        // Phone Number (Egypt format)
        RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .Matches(@"^01[0-9]{9}$")
                .WithMessage("Phone number must be 11 digits starting with 01.")
                .When(x => x.PhoneNumber != null);

        // Alternative Phone (optional but validated if provided)
        RuleFor(x => x.AlternativePhone)
                .Matches(@"^01[0-9]{9}$")
                .When(x => !string.IsNullOrWhiteSpace(x.AlternativePhone))
                .WithMessage("Alternative phone must be 11 digits starting with 01.")
                .When(x => !string.IsNullOrWhiteSpace(x.AlternativePhone));

        // Address
        RuleFor(x => x.Address)
                .NotEmpty()
                .WithMessage("Address is required.")
                .MaximumLength(200)
                .WithMessage("Address cannot exceed 200 characters.")
                .When(x => x.Address != null);

        // City (optional but limit length لو حابة)
        RuleFor(x => x.City)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.City));

        // National ID (optional but must be 14 digits if provided)
        RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("National ID is required for individual customers.")
                .Matches(@"^[0-9]{14}$").WithMessage("National ID must be 14 digits.")
                .When(x => x.Type == CustomerType.Individual && x.NationalId != null);

        // Tax Number (optional but exactly 14 digits if provided)
        RuleFor(x => x.TaxNumber)
             .NotEmpty().WithMessage("Tax number is required for company customers.")
             .Length(14).WithMessage("Tax number must be exactly 14 digits.")
             .Matches(@"^\d{14}$").WithMessage("Tax number must contain digits only.")
             .When(x => x.Type == CustomerType.Company && x.TaxNumber != null);

        // Customer Type
        RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Invalid customer type.");
    }
}
