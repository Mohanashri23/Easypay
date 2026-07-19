using System.ComponentModel.DataAnnotations;

namespace EasypayAPI.DTOs
{
    public class EmployeeCreateDto
    {
        [Required]
        public string FirstName { get; set; }
            = string.Empty;

        [Required]
        public string LastName { get; set; }
            = string.Empty;

        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }

        [Required]
        public string Department { get; set; }
            = string.Empty;

        [Required]
        public string Designation { get; set; }
            = string.Empty;

        public string EmploymentType { get; set; }
            = "Full-time";

        public DateTime? DateOfJoining { get; set; }

        [Required]
        public decimal BasicSalary { get; set; }

        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? EmergencyContact { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? PAN_Number { get; set; }
        public int? ManagerId { get; set; }

        // Login details
        [Required]
        public string Username { get; set; }
            = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; }
            = string.Empty;

        [Required]
        public string Password { get; set; }
            = string.Empty;

        [Required]
        public string Role { get; set; }
            = string.Empty;
    }

    public class EmployeeUpdateDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? EmploymentType { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public decimal? BasicSalary { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? EmergencyContact { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? PAN_Number { get; set; }
        public int? ManagerId { get; set; }
    }

    public class EmployeeResponseDto
    {
        public int EmployeeId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
            = string.Empty;
        public string LastName { get; set; }
            = string.Empty;
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string EmploymentType { get; set; }
            = string.Empty;
        public DateTime? DateOfJoining { get; set; }
        public decimal? BasicSalary { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? EmergencyContact { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? PAN_Number { get; set; }
        public int? ManagerId { get; set; }
        public bool IsActive { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? Role { get; set; }
    }
}