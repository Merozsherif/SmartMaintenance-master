
namespace SM.Application.DTOs.Auth;

public class AuthResponse
{
      public required string AccessToken { get; set; }
      public required string RefreshToken { get; set; }
      public DateTime RefreshTokenExpiry { get; set; }
      public UserSimple? User { get; set; }
}
