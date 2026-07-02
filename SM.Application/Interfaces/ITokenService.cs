using SM.Core.Entities;

namespace SM.Application.Interfaces;

public interface ITokenService
{
      Task<string> GenerateAccessToken(User user);
      Task<RefreshToken> CreateRefreshTokenAsync(int userId);
}
