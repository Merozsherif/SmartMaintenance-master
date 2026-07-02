using System;
using Microsoft.EntityFrameworkCore;
using SM.Application.Interfaces;
using SM.Core.Entities;
using SM.Infra.Data;

namespace SM.Infra.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
      readonly DatabaseContext context;
      readonly DbSet<RefreshToken> tokens;
      public RefreshTokenRepository(DatabaseContext ctx)
      {
            context = ctx;
            tokens = context.RefreshTokens;
      }


      public async Task<RefreshToken> CreateRefreshTokenAsync(int userId, string token, double expiryDays)
      {
            var refreshToken = new RefreshToken
            {
                  Token = token,
                  UserId = userId,
                  ExpiryDate = DateTime.UtcNow.AddDays(expiryDays),
                  CreatedAt = DateTime.UtcNow,
                  IsRevoked = false,
            };

            await tokens.AddAsync(refreshToken);
            return refreshToken;
      }

      public async Task<List<RefreshToken>> GetByTokenIdAsync(int id)
      {
            return await context.RefreshTokens.Where(token => token.Id == id && !token.IsRevoked).ToListAsync();
      }

      public async Task<List<RefreshToken>> GetByUserIdAsync(int id)
      {
            return await context.RefreshTokens.Where(t => t.UserId == id && !t.IsRevoked).ToListAsync();
      }

      public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
      {
            return await context.RefreshTokens.Include(rt => rt.User).FirstOrDefaultAsync(rt => rt.Token == token && !rt.IsRevoked);
      }
}

