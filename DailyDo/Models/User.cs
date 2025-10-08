using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace DailyDo.Models
{
    public class User : IdentityUser
    {
        [StringLength(100)]
        public string? FullName { get; set; }

        public string BaseColor { get; set; } = "#3b82f6"; // Varsayılan renk

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<DoTask> Tasks { get; set; } = new List<DoTask>();
    }
}