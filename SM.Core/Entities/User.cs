using Microsoft.AspNetCore.Identity;

namespace SM.Core.Entities;

public class User : IdentityUser<int>
{
      public string FullName { get; set; } = string.Empty;
      public bool IsActive { get; set; } = true;
      public string? RefreshToken { get; set; }
      public DateTime? RefreshTokenExpiryDate { get; set; }
      public DateTime CreatedAt { get; set; }
      public DateTime? LastLoginAt { get; set; }

      //nav
      public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
