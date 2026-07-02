using System;
using FluentValidation;
using SM.Application.DTOs.Requests;

namespace SM.Application.Validators.Requests;

public class UpdateAssignTechnicianValidator : AbstractValidator<UpdateAssignTechnician>
{
      public UpdateAssignTechnicianValidator()
      {
            RuleFor(x => x.AssignedTechnicianId).GreaterThan(0).WithMessage("Assigned technician id must be greater than 0.");
      }
}
