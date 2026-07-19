using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("Employees")]
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }
            = string.Empty;

        [MaxLength(10)]
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(100)]
        public string? Designation { get; set; }

        [MaxLength(50)]
        public string EmploymentType { get; set; }
            = "Full-time";

        public DateTime? DateOfJoining { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? BasicSalary { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? EmergencyContact { get; set; }

        [MaxLength(50)]
        public string? BankAccountNumber { get; set; }

        [MaxLength(20)]
        public string? PAN_Number { get; set; }

        public int? ManagerId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
            = DateTime.Now;

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [ForeignKey("ManagerId")]
        public Employee? Manager { get; set; }

        public ICollection<Payroll> Payrolls { get; set; }
            = new List<Payroll>();
        public ICollection<LeaveRequest> LeaveRequests
        { get; set; } = new List<LeaveRequest>();
        public ICollection<TimeSheet> TimeSheets
        { get; set; } = new List<TimeSheet>();
        public ICollection<Benefit> Benefits
        { get; set; } = new List<Benefit>();
    }
}