using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SM.Core.Enums;

namespace SM.Core.Entities;

public class Customer
{
      [Key]
      [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
      public int Id { get; set; }
      public required string FullName { get; set; }
      public required string Email { get; set; }
      public string? PhoneNumber { get; set; }
      public string? AlternativePhone { get; set; }

      //بيانات اضافية 
      public required string Address { get; set; }
      public string? City { get; set; }
      public string? NationalId { get; set; }//للافراد
      public string? TaxNumber { get; set; } // اللشركات 
      public CustomerType Type { get; set; } // Individual, Company

      //تواريخ
      private DateTime createdAt;
      public DateTime CreatedAt
      {
            get => createdAt;
            set => createdAt = DateTime.SpecifyKind(value, DateTimeKind.Utc);
      }
      private DateTime? updateAt;
      public DateTime? UpdatedAt
      {
            get => updateAt;
            set => updateAt = value != null ? DateTime.SpecifyKind((DateTime)value, DateTimeKind.Utc) : null;
      }
}
