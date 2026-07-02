using SM.Application.DTOs.Common;
using SM.Core.Enums;

namespace SM.Application.DTOs.Requests;

public class MaintenanceFilterRequest : FilterRequest
{
      public RequestPriority? Priority { get; set; }
      public RequestStatus? Status { get; set; }
      public DateTime? ScheduledDate { get; set; }
      public int? CustomerId { get; set; }
      public int? TechnicianId { get; set; }
}
