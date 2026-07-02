using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SM.Core.Enums;

namespace SM.Core.Entities;

public class MaintenanceRequest
{
      [Key]
      [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
      public int Id { get; set; }
      public required string RequestNumber { get; set; }
      //البيانات الأساسية
      public required string Title { get; set; }
      public required string Description { get; set; }
      public RequestPriority Priority { get; set; }
      public RequestStatus Status { get; set; }

      //التواريخ
      private DateTime createdAt;
      public DateTime CreatedAt { get => createdAt; set => createdAt = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
      private DateTime? scheduledDate;
      public DateTime? ScheduledDate { get => scheduledDate; set => scheduledDate = value != null ? DateTime.SpecifyKind((DateTime)value, DateTimeKind.Utc) : null; }

      //foreign keys
      public int CustomerId { get; set; }
      public Customer Customer { get; set; } = null!;

      public int? AssignedTechnicianId { get; set; }
      public User? AssignedTechnician { get; set; }

}
