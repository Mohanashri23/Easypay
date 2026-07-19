using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("ComplianceReports")]
    public class ComplianceReport
    {
        [Key]
        public int ReportId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ReportName { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ReportType { get; set; }
            = string.Empty;

        public int? Month { get; set; }
        public int? Year { get; set; }
        public int GeneratedBy { get; set; }
        public DateTime GeneratedAt { get; set; }
            = DateTime.Now;

        [MaxLength(255)]
        public string? FilePath { get; set; }

        [ForeignKey("GeneratedBy")]
        public User? User { get; set; }
    }
}
