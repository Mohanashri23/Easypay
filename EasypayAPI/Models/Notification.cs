using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasypayAPI.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Message { get; set; }
            = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Type { get; set; }
            = string.Empty;

        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; }
            = DateTime.Now;

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}