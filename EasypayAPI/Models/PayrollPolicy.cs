using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("PayrollPolicies")]
    public class PayrollPolicy
    {
        [Key]
        public int PolicyId { get; set; }

        [Required]
        [MaxLength(100)]
        public string PolicyName { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(50)]
        public string PolicyType { get; set; }
            = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Percentage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? FixedAmount { get; set; }

        public DateTime? ApplicableFrom { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
            = DateTime.Now;

        [ForeignKey("CreatedBy")]
        public User? User { get; set; }
    }
}