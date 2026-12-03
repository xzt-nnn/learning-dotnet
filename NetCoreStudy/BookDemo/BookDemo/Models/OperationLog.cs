using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookDemo.Models
{
    [Table("OperationLogs")]
    public class OperationLog
    {
        public long Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Action { get; set; } = string.Empty;

        public int? TargetId { get; set; }

        [MaxLength(500)]
        public string? Detail { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}