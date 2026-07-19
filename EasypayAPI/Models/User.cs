using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Email { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Role { get; set; }
            = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
            = DateTime.Now;

        public DateTime? LastLoginAt { get; set; }

        // Navigation Properties
        public Employee? Employee { get; set; }

        public ICollection<Notification>
            Notifications
        { get; set; }
            = new List<Notification>();

        public ICollection<AuditLog>
            AuditLogs
        { get; set; }
            = new List<AuditLog>();
    }
}