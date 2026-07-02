using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SM.Core.Enums;

namespace SM.Core.Entities;

public class Attachment
{
      [Key]
      [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
      public int Id { get; set; }
      public required string FileName { get; set; }//الاسم الاصلى
      public required string StoredFileName { get; set; }//اسمه بعد التخزين
      public required string FilePath { get; set; }//مسار التخزين الكامل
      public required string ContentType { get; set; }//MIME نوع
      public long FileSize { get; set; }//بالبايت
      public string? Description { get; set; }
      public bool IsPublic { get; set; } = false;
      public AttachmentType Type { get; set; }
      

      //تواريخ
      private DateTime uploadedAt;
      public DateTime UploadedAt
      {
            get => uploadedAt;
            set => uploadedAt = DateTime.SpecifyKind(value, DateTimeKind.Utc);
      }

      //forign keys
      public int? MaintenanceRequestId { get; set; }
      public MaintenanceRequest? MaintenanceRequest { get; set; }
      public int? UploadedById { get; set; }
      public User? UploadedBy { get; set; }

}
