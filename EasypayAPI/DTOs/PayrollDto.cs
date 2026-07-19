using System.ComponentModel.DataAnnotations;

namespace EasypayAPI.DTOs
{
    public class PayrollCreateDto
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        [Required]
        public int Year { get; set; }

        public int ProcessedBy { get; set; }
    }

    public class PayrollResponseDto
    {
        public int PayrollId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
            = string.Empty;
        public string Department { get; set; }
            = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal PFDeduction { get; set; }
        public decimal TaxDeduction { get; set; }
        public decimal Bonus { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimeAmount { get; set; }
        public int LeaveDays { get; set; }
        public decimal LeaveDeduction { get; set; }
        public decimal GrossSalary { get; set; }
        public decimal NetSalary { get; set; }
        public string Status { get; set; }
            = string.Empty;
        public DateTime ProcessedDate { get; set; }
    }

    public class PayrollUpdateStatusDto
    {
        [Required]
        public string Status { get; set; }
            = string.Empty;
    }
}
