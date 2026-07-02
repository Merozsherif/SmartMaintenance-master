using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SM.Application.Interfaces;
using SM.Application.Interfaces.General;
using SM.Core.Entities;
using SM.Infra.Settings;

namespace SM.Infra.Services;

public class TokenServices(IOptions<JwtSettings> jwtOptions, UserManager<User> userManager, IUnitOfWork unitOfWork) : ITokenService
{
      readonly JwtSettings jwt = jwtOptions.Value;
      readonly UserManager<User> userMng = userManager;
      readonly IUnitOfWork unit = unitOfWork;

      public async Task<string> GenerateAccessToken(User user)
      {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(jwt.Secret);

            var roles = await userMng.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                  new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                  new(JwtRegisteredClaimNames.Email, user.Email??""),
                  new(JwtRegisteredClaimNames.Name, user.FullName??""),
                  new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                  Subject = new ClaimsIdentity(claims),
                  Expires = DateTime.UtcNow.AddMinutes(jwt.AccessTokenExpiryMinutes),
                  Issuer = jwt.Issuer,
                  Audience = jwt.Audience,
                  SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature
                  ),
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
      }

      public static string GenerateRefreshToken() => Guid.NewGuid().ToString();

      public async Task<RefreshToken> CreateRefreshTokenAsync(int userId)
      {
            //عشان الغي التوكن القديم
            var existingTokens = await unit.RefreshTokenRepository.GetByUserIdAsync(userId);
            foreach (var token in existingTokens)
            {
                  token.IsRevoked = true;
            }

            var refreshToken = await unit.RefreshTokenRepository.CreateRefreshTokenAsync(userId, GenerateRefreshToken(), jwt.RefreshTokenExpiryDays);
            await unit.SaveChangesAsync();

            return refreshToken;
      }
}
