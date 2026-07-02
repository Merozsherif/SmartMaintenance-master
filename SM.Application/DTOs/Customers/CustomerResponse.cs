using System;
using SM.Core.Enums;

namespace SM.Application.DTOs.Customers;

public class CustomerResponse
{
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
      public string TypeName => Type.ToString();

      public DateTime CreatedAt { get; set; }
      public DateTime? UpdatedAt { get; set; } = null;
}
