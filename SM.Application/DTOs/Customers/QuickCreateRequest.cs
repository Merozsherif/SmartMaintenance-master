using System;
using SM.Core.Enums;

namespace SM.Application.DTOs.Customers;

public class QuickCreateRequest
{
      public string FullName { get; set; } = string.Empty;

      public string Email { get; set; } = string.Empty;

      public string Address { get; set; } = string.Empty;

      public CustomerType Type { get; set; } = CustomerType.Individual; // Individual, Company

}
