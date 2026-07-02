using System;
using SM.Application.DTOs.Common;
using SM.Core.Enums;

namespace SM.Application.DTOs.Customers;

public class CustomerFilterRequest : FilterRequest
{
      public string? City { get; set; }
      public CustomerType? Type { get; set; }
}
