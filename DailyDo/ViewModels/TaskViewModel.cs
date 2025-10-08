using DailyDo.Models;
using System.ComponentModel.DataAnnotations;

namespace DailyDo.ViewModels
{
    public class TaskViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Görev başlığı gereklidir")]
        [StringLength(200, ErrorMessage = "Görev başlığı en fazla 200 karakter olabilir")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Tarih gereklidir")]
        public DateTime DueDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Kategori gereklidir")]
        public TaskCategory Category { get; set; }

        public bool IsCompleted { get; set; }
    }

    public class TaskStatsViewModel
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int TodayTotalTasks { get; set; }
        public int TodayCompletedTasks { get; set; }

        public double CompletionRate
        {
            get
            {
                if (TotalTasks == 0) return 0;
                return (CompletedTasks * 100.0) / TotalTasks;
            }
        }

        public double TodayCompletionRate
        {
            get
            {
                if (TodayTotalTasks == 0) return 0;
                return (TodayCompletedTasks * 100.0) / TodayTotalTasks;
            }
        }
    }
}