using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("Payroll")]
    public class Payroll
    {
        [Key]
        public int PayrollId { get; set; }
        public int EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BasicSalary { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal HRA { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PFDeduction { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxDeduction { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Bonus { get; set; } = 0;

        [Column(TypeName = "decimal(5,2)")]
        public decimal OvertimeHours { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal OvertimeAmount { get; set; } = 0;

        public int LeaveDays { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal LeaveDeduction { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrossSalary { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetSalary { get; set; } = 0;

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public int ProcessedBy { get; set; }
        public DateTime ProcessedDate { get; set; }
            = DateTime.Now;

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
