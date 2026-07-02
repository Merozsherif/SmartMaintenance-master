using System;
using SM.Core.Enums;

namespace SM.Application.DTOs.Requests;

public class MaintenanceReqRequest
{
      public string Title { get; set; } = string.Empty;
      public string Description { get; set; } = string.Empty;
      public RequestPriority Priority { get; set; } = RequestPriority.Medium;
      public int CustomerId { get; set; }
      public DateTime? ScheduledDate { get; set; } = null;
      public int? AssignedTechnicianId { get; set; } = null; //اختياري عشان لو العميل عايز فني محدد
}
