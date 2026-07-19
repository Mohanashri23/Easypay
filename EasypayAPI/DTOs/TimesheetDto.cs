using System.ComponentModel.DataAnnotations;


namespace EasypayAPI.DTOs
{
    public class TimesheetCreateDto
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public DateTime WorkDate { get; set; }

        [Required]
        [Range(1, 24)]
        public decimal HoursWorked { get; set; }

        public string? Description { get; set; }
    }

    public class TimesheetResponseDto
    {
        public int TimesheetId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
            = string.Empty;
        public DateTime WorkDate { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal NormalHours { get; set; }
        public decimal OvertimeHours { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; }
            = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }

    public class TimesheetUpdateDto
    {
        [Required]
        public string Status { get; set; }
            = string.Empty;
    }
}