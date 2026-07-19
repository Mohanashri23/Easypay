using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("TimeSheets")]
    public class TimeSheet
    {
        [Key]
        public int TimesheetId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime WorkDate { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal HoursWorked { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal NormalHours { get; set; } = 8;

        [Column(TypeName = "decimal(5,2)")]
        public decimal OvertimeHours { get; set; } = 0;

        [MaxLength(255)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Submitted";

        public DateTime SubmittedAt { get; set; }
            = DateTime.Now;

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
