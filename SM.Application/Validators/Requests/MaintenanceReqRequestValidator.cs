using System;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using SM.Application.Constants;
using SM.Application.DTOs.Requests;
using SM.Core.Entities;

namespace SM.Application.Validators.Requests;

public class MaintenanceReqRequestValidator : AbstractValidator<MaintenanceReqRequest>
{
      private readonly UserManager<User> _userManager;
      public MaintenanceReqRequestValidator(UserManager<User> user)
      {
            _userManager = user;

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(1000);

            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("CustomerId must be greater than 0.");

            RuleFor(x => x.ScheduledDate)
                .GreaterThan(DateTime.UtcNow)
                .When(x => x.ScheduledDate.HasValue)
                .WithMessage("Scheduled date must be in the future.");

            RuleFor(x => x.Priority)
                .IsInEnum()
                .WithMessage("Invalid priority value.");

      }

}

public class MaintenanceReqRequestAsyncValidator(UserManager<User> userManager)
{
      private readonly UserManager<User> _userManager = userManager;

      public async Task<bool> ValidatePreferredTechnicianAsync(int? technicianId)
      {
            if (!technicianId.HasValue) return true;

            var user = await _userManager.FindByIdAsync(technicianId.Value.ToString());
            if (user == null) return false;

            var roles = await _userManager.GetRolesAsync(user);
            return roles.Contains(AppRoles.Technician);
      }
}
