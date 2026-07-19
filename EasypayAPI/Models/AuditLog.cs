using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("AuditLogs")]
    public class AuditLog
    {
        [Key]
        public int LogId { get; set; }
        public int UserId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Action { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(100)]
        public string TableAffected { get; set; }
            = string.Empty;

        public int? RecordId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }

        [MaxLength(50)]
        public string? IPAddress { get; set; }

        public DateTime Timestamp { get; set; }
            = DateTime.Now;

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}