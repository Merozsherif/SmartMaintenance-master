
using FluentValidation;
using SM.Application.DTOs.Auth;

namespace SM.Application.Validators.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
      public RegisterRequestValidator()
      {
            RuleFor(x => x.FullName)
                  .NotEmpty()
                  .WithMessage("Full name is required.")
                  .MinimumLength(3)
                  .WithMessage("Full name cannot be less than 3 charachers.")
                  .MaximumLength(100)
                  .WithMessage("Full name cannot exceed 100 charachers.");
            RuleFor(x => x.Password)
                  .NotEmpty()
                  .WithMessage("Password is required.")
                  .MinimumLength(6)
                  .WithMessage("Password must be more than 6 characters.");
            RuleFor(x => x.Email)
                  .NotEmpty()
                  .WithMessage("Email is required.")
                  .EmailAddress()
                  .WithMessage("Invalid email format.");
            RuleFor(x => x.Role)
                  .NotEmpty()
                  .WithMessage("Role is required.")
                  .Must(role => new[] { "Admin", "Manager", "Technician" }
                      .Contains(role))
                  .WithMessage("Role must be Admin, Manager, or Technician.");
      }
}
