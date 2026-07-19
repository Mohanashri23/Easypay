using Asp.Versioning;
using EasypayAPI.Data;
using EasypayAPI.DTOs;
using EasypayAPI.Helpers;
using EasypayAPI.Models;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EasypayAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly EasypayDbContext _context;
        private readonly JwtHelper _jwtHelper;
        private readonly IConfiguration _configuration;

        public AuthController(
            EasypayDbContext context,
            JwtHelper jwtHelper,
            IConfiguration configuration)
        {
            _context = context;
            _jwtHelper = jwtHelper;
            _configuration = configuration;
        }

        // POST: api/v1/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto loginDto)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u =>
                        u.Email == loginDto.Email
                        && u.IsActive == true);

                if (user == null)
                    return Unauthorized(new
                    {
                        message = "Invalid email or password"
                    });

                var hashedPassword = HashPassword(
                    loginDto.Password);

                if (user.PasswordHash != hashedPassword)
                    return Unauthorized(new
                    {
                        message = "Invalid email or password"
                    });

                var token = _jwtHelper
                    .GenerateToken(user);

                user.LastLoginAt = DateTime.Now;
                await _context.SaveChangesAsync();

                int? employeeId = null;
                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e =>
                        e.UserId == user.UserId);
                if (employee != null)
                {
                    employeeId = employee.EmployeeId;
                }

                return Ok(new LoginResponseDto
                {
                    Token = token,
                    UserId = user.UserId,
                    EmployeeId = employeeId,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    ExpiresAt = DateTime.Now
                        .AddMinutes(60)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Login failed",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/auth/google-login (OAuth)
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin(
            [FromBody] GoogleLoginDto dto)
        {
            try
            {
                var clientId = _configuration[
                    "GoogleAuth:ClientId"];

                var settings = new GoogleJsonWebSignature
                    .ValidationSettings
                {
                    Audience = new[] { clientId }
                };

                // Verify the Google token
                var payload = await GoogleJsonWebSignature
                    .ValidateAsync(
                        dto.Credential, settings);

                // Only existing users can login
                var user = await _context.Users
                    .FirstOrDefaultAsync(u =>
                        u.Email == payload.Email
                        && u.IsActive == true);

                if (user == null)
                    return Unauthorized(new
                    {
                        message = "No Easypay account " +
                            "found for this Google " +
                            "email. Contact your admin."
                    });

                var token = _jwtHelper
                    .GenerateToken(user);

                user.LastLoginAt = DateTime.Now;
                await _context.SaveChangesAsync();

                int? employeeId = null;
                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e =>
                        e.UserId == user.UserId);
                if (employee != null)
                {
                    employeeId = employee.EmployeeId;
                }

                return Ok(new LoginResponseDto
                {
                    Token = token,
                    UserId = user.UserId,
                    EmployeeId = employeeId,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    ExpiresAt = DateTime.Now
                        .AddMinutes(60)
                });
            }
            catch (InvalidJwtException)
            {
                return Unauthorized(new
                {
                    message = "Invalid Google token"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Google login failed",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterDto registerDto)
        {
            try
            {
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u =>
                        u.Email == registerDto.Email);

                if (existingUser != null)
                    return BadRequest(new
                    {
                        message = "Email already exists"
                    });

                var existingUsername = await _context
                    .Users.FirstOrDefaultAsync(u =>
                        u.Username == registerDto.Username);

                if (existingUsername != null)
                    return BadRequest(new
                    {
                        message = "Username already exists"
                    });

                var user = new User
                {
                    Username = registerDto.Username,
                    Email = registerDto.Email,
                    PasswordHash = HashPassword(
                        registerDto.Password),
                    Role = registerDto.Role,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "User registered successfully",
                    userId = user.UserId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Registration failed",
                    error = ex.Message
                });
            }
        }

        // POST: api/v1/auth/reset-password
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordDto dto)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u =>
                        u.Email == dto.Email);

                if (user == null)
                    return NotFound(new
                    {
                        message = "Email not found"
                    });

                user.PasswordHash = HashPassword(
                    dto.NewPassword);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Password reset successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Failed to reset password",
                    error = ex.Message
                });
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8
                .GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}