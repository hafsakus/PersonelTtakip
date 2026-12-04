using System.ComponentModel.DataAnnotations;

namespace PersonelTakipApp.Models
{
    public class AuditLog
    {
        public long Id { get; set; }

        [Required]
        public string ActorUserId { get; set; } = string.Empty;
        public ApplicationUser? ActorUser { get; set; }

        [Required]
        [MaxLength(100)]
        public string ActionType { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string TargetEntity { get; set; } = string.Empty;

        [Required]
        [MaxLength(64)]
        public string TargetRecordId { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string Summary { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}