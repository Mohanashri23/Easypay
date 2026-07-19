using System.ComponentModel.DataAnnotations;

namespace EasypayAPI.DTOs
{
    // Login Request
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }
            = string.Empty;

        [Required]
        public string Password { get; set; }
            = string.Empty;
    }

    // Login Response
    public class LoginResponseDto
    {
        public string Token { get; set; }
            = string.Empty;
        public int UserId { get; set; }
        public int? EmployeeId { get; set; }
        public string Username { get; set; }
            = string.Empty;
        public string Email { get; set; }
            = string.Empty;
        public string Role { get; set; }
            = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }

    // Register Request
    public class RegisterDto
    {
        [Required]
        public string Username { get; set; }
            = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; }
            = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; }
            = string.Empty;

        [Required]
        public string Role { get; set; }
            = string.Empty;
    }

    // Reset Password Request
    public class ResetPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
            = string.Empty;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; }
            = string.Empty;
    }
}