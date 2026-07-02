using System;

namespace SM.Application.DTOs.Requests;

public class UpdateAssignTechnician
{
      public int AssignedTechnicianId { get; set; }
      public DateTime? ScheduledDate { get; set; } = null;
}
