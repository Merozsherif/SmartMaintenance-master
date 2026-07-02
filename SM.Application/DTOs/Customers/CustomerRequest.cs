using System;
using SM.Core.Enums;

namespace SM.Application.DTOs.Customers;

public class CustomerRequest
{
      public string FullName { get; set; } = string.Empty;

      public string Email { get; set; } = string.Empty;

      public string PhoneNumber { get; set; } = string.Empty;

      public string? AlternativePhone { get; set; }
      public string Address { get; set; } = string.Empty;

      public string? City { get; set; }

      public string? NationalId { get; set; }

      public string? TaxNumber { get; set; } // اللشركات 

      public CustomerType Type { get; set; } = CustomerType.Individual; // Individual, Company

}
