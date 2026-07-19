using System.ComponentModel.DataAnnotations;

namespace EasypayAPI.DTOs
{
    public class LeaveCreateDto
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public string LeaveType { get; set; }
            = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public string Reason { get; set; }
            = string.Empty;
    }

    public class LeaveUpdateDto
    {
        [Required]
        public string Status { get; set; }
            = string.Empty;

        public int ApprovedBy { get; set; }
    }

    public class LeaveResponseDto
    {
        public int LeaveId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
            = string.Empty;
        public string LeaveType { get; set; }
            = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
            = string.Empty;
        public string Status { get; set; }
            = string.Empty;
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
