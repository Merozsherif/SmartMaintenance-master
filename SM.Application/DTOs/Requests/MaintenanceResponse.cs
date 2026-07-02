using System;
using SM.Core.Enums;

namespace SM.Application.DTOs.Requests;

public class MaintenanceResponse
{
      public int Id { get; set; }
      public string RequestNumber { get; set; } = string.Empty;

      //البيانات الأساسية
      public string Title { get; set; } = string.Empty;
      public string Description { get; set; } = string.Empty;
      public RequestPriority Priority { get; set; }
      public string PriorityName => Priority.ToString();
      public RequestStatus Status { get; set; }
      public string StatusName => Status.ToString();

      //التواريخ
      public DateTime CreatedAt { get; set; }
      public DateTime? ScheduledDate { get; set; }

      public CustomerSimple? Customer { get; set; }
      public TechnicianSimple? AssignedTechnician { get; set; }
}

public class CustomerSimple
{
      public int Id { get; set; }
      public string FullName { get; set; } = string.Empty;
      public string PhoneNumber { get; set; } = string.Empty;
}

public class TechnicianSimple
{
      public int Id { get; set; }
      public string FullName { get; set; } = string.Empty;
}