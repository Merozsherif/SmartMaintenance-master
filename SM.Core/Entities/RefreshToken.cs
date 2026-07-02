using System;

namespace SM.Core.Entities;

public class RefreshToken
{
      public int Id { get; set; }
      public required string Token { get; set; }
      public bool IsRevoked { get; set; }

      private DateTime createdAt;
      public DateTime CreatedAt { get => createdAt; set => createdAt = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
      private DateTime expiryDate;
      public DateTime ExpiryDate { get => expiryDate; set => expiryDate = DateTime.SpecifyKind(value, DateTimeKind.Utc); }

      public int UserId { get; set; }
      public User? User { get; set; }
}
