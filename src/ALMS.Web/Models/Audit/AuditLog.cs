using System.ComponentModel.DataAnnotations;

namespace ALMS.Web.Models.Audit
{
    public class AuditLog
    {
        public int Id { get; set; }

        [Required]
        public string PerformedByUserId { get; set; } = string.Empty;

        [Required]
        public string TargetUserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Action { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}