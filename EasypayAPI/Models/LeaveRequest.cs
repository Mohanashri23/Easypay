using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("LeaveRequests")]
    public class LeaveRequest
    {
        [Key]
        public int LeaveId { get; set; }
        public int EmployeeId { get; set; }

        [Required]
        [MaxLength(50)]
        public string LeaveType { get; set; }
            = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; } = 0;

        [Required]
        [MaxLength(255)]
        public string Reason { get; set; }
            = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
            = DateTime.Now;

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}