using System;
using SM.Core.Entities;

namespace SM.Application.Interfaces;

public interface IRefreshTokenRepository
{
      Task<List<RefreshToken>> GetByUserIdAsync(int id);
      Task<List<RefreshToken>> GetByTokenIdAsync(int id);
      Task<RefreshToken?> GetRefreshTokenAsync(string token);

      Task<RefreshToken> CreateRefreshTokenAsync(int userId, string token, double expiryDays);

}
