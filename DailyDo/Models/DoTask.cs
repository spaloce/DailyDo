using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DailyDo.Models
{
    public class DoTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; } = false;

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public TaskCategory Category { get; set; }

        // Foreign key
        public string UserId { get; set; } = string.Empty;

        // Navigation property
        public virtual User User { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
    }

    public enum TaskCategory
    {
        Kişisel=1,
        İş=2,
        Ev=3,
        Sağlık=4
    }
}