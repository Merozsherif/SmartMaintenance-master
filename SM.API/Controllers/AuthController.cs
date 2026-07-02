using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SM.Application.DTOs.Auth;
using SM.Application.Interfaces.General;
using SM.Core.Entities;
using SM.Infra.Repositories.General;
using SM.Infra.Services;

namespace SM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IUnitOfWork unitOfWork, UserManager<User> userManager, TokenServices tokenServices) : ControllerBase
    {
        readonly IUnitOfWork unit = unitOfWork;
        readonly UserManager<User> userMng = userManager;
        readonly TokenServices tokenSrv = tokenServices;

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            //اتاكد ان فى يوزر الاول 
            var user = await userMng.FindByEmailAsync(request.Email);
            if (user == null || !await userMng.CheckPasswordAsync(user, request.Password)) return Unauthorized(new { message = "Invalid email or password" });

            if (!user.IsActive) return Unauthorized(new { message = "Account is deactivated" });

            var roles = await userMng.GetRolesAsync(user);

            var accessToken = await tokenSrv.GenerateAccessToken(user);
            var refreshToken = await tokenSrv.CreateRefreshTokenAsync(user.Id);

            //تحديث اخر دخول
            user.LastLoginAt = DateTime.UtcNow;
            await userMng.UpdateAsync(user);

            return Ok(
                new AuthResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken.Token,
                    RefreshTokenExpiry = refreshToken.ExpiryDate,
                    User = new UserSimple
                    {
                        Id = user.Id,
                        FullName = user.FullName,
                        Email = user.Email ?? "",
                        Role = roles.FirstOrDefault() ?? "",

                    }
                }
            );

        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var existingUser = await userMng.FindByNameAsync(request.Email);
            if (existingUser != null) return BadRequest(new { message = "Email already exists!" });

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
            };

            var result = await userMng.CreateAsync(user, request.Password);
            if (!result.Succeeded) return BadRequest(new { errors = result.Errors });

            //اضيفله دور
            await userMng.AddToRoleAsync(user, request.Role);

            //و اعمل التوكن
            var accessToken = await tokenSrv.GenerateAccessToken(user);
            var refreshToken = await tokenSrv.CreateRefreshTokenAsync(user.Id);

            return Ok(
                new AuthResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken.Token,
                    RefreshTokenExpiry = refreshToken.ExpiryDate,
                    User = new UserSimple
                    {
                        Id = user.Id,
                        FullName = user.FullName,
                        Email = user.Email,
                        Role = request.Role,
                    }

                }
            );
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            //اجيب معرف المستخدم
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int id = int.Parse(userId ?? "");

            //الغى التوكنز 
            var tokens = await unit.RefreshTokenRepository.GetByTokenIdAsync(id);
            foreach (var token in tokens)
            {
                token.IsRevoked = true;
            }

            await unit.SaveChangesAsync();
            return Ok(new { message = "Logged out successfully !" });
        }

        [Authorize]
        [HttpPost("changePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
            var user = await userMng.FindByIdAsync(userId.ToString());
            if (user == null) return NotFound(new { errors = "User not found!" });
            var result = await userMng.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded) return BadRequest(new { errors = result.Errors });
            return Ok(new { message = "Password changed successfully!" });
        }

        [HttpPost("refreshToken")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequest request)
        {
            var refreshToken = await unit.RefreshTokenRepository.GetRefreshTokenAsync(request.RefreshToken);
            if (refreshToken == null) return Unauthorized("Invalid refresh token.");
            if (refreshToken.ExpiryDate < DateTime.UtcNow)
            {
                refreshToken.IsRevoked = true;
                await unit.SaveChangesAsync();
                return Unauthorized("Refresh token expire!");
            }

            var accessToken = refreshToken.User != null ? await tokenSrv.GenerateAccessToken(refreshToken.User) : "";
            var newRefreshToken = await tokenSrv.CreateRefreshTokenAsync(refreshToken.UserId);

            refreshToken.IsRevoked = true;
            await unit.SaveChangesAsync();

            return Ok(
                new
                {
                    AccessToken = accessToken,
                    RefreshToken = newRefreshToken.Token,
                    ExpiresAt = newRefreshToken.ExpiryDate,
                }
            );
        }
    }
}
