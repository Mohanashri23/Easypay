using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("Benefits")]
    public class Benefit
    {
        [Key]
        public int BenefitId { get; set; }
        public int EmployeeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string BenefitType { get; set; }
            = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        public DateTime EffectiveDate { get; set; }
        public DateTime? EndDate { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }
            = DateTime.Now;

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}