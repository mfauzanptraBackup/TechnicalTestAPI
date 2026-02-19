using Microsoft.AspNetCore.Mvc;
using TechnicalTestAPI.Data;
using TechnicalTestAPI.Models;
using TechnicalTestAPI.DTOs;
using TechnicalTestAPI.Services;
using System.Linq;
using System.Threading.Tasks;
using System;
using TechnicalTestAPI.Helper;
using Microsoft.AspNetCore.RateLimiting;

namespace TechnicalTestAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }
        [EnableRateLimiting("loginLimiter")]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (_context.Users.Any(u => u.Username == dto.Username))
                return BadRequest(new { message = "Username already exists" });

            var user = new User
            {
                Username = dto.Username,
                Password = PasswordHelper.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Register success" });
        }

        [EnableRateLimiting("loginLimiter")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == dto.Username);

            if (user == null || !PasswordHelper.VerifyPassword(dto.Password, user.Password))
                return Unauthorized(new { message = "Invalid credentials" });

            var accessToken = _jwtService.GenerateToken(user.Id, user.Username);
            var refreshToken = TokenHelper.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                authentication_token = accessToken,
                refresh_token = refreshToken
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(RefreshTokenDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.RefreshToken == dto.RefreshToken);

            if (user == null)
                return Unauthorized(new { message = "Invalid refresh token" });

            if (user.RefreshTokenExpiryTime < DateTime.UtcNow)
                return Unauthorized(new { message = "Refresh token expired" });

            var newAccessToken = _jwtService.GenerateToken(user.Id, user.Username);

            var newRefreshToken = TokenHelper.GenerateRefreshToken();
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                authentication_token = newAccessToken,
                refresh_token = newRefreshToken
            });
        }
    }
}
