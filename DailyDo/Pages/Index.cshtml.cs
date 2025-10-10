using DailyDo.Data;
using DailyDo.Models;
using DailyDo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DailyDo.Pages
{
    [Authorize]
    public class IndexModel : BasePageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context, UserManager<User> userManager)
            : base(userManager)
        {
            _context = context;
        }

        public List<DoTask> TodayTasks { get; set; } = new();
        public List<DoTask> TomorrowTasks { get; set; } = new();
        public List<DoTask> ThisWeekTasks { get; set; } = new();
        public TaskStatsViewModel Stats { get; set; } = new();
        public User Kullanici { get; set;}

        [BindProperty]
        public TaskViewModel NewTask { get; set; } = new();

        public class TaskListPartialModel
        {
            public List<DoTask> Tasks { get; set; } = new();
        }

        // ... diðer metodlar ayný kalacak
        public async Task OnGetAsync()
        {
            await SetBaseColor(); // BaseColor'ý ayarla
            await LoadTasks();
        }

        public async Task<IActionResult> OnPostAddTaskAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadTasks();
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Login");

            var task = new DoTask
            {
                Title = NewTask.Title,
                Description = NewTask.Description,
                DueDate = NewTask.DueDate,
                Category = NewTask.Category,
                UserId = user.Id,
                CreatedAt = DateTime.Now
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Görev baþarýyla eklendi!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return new JsonResult(new { success = false, message = "Görev bulunamadý." });

            task.IsCompleted = !task.IsCompleted;
            task.CompletedAt = task.IsCompleted ? DateTime.Now : null;

            await _context.SaveChangesAsync();

            // Kullanýcýyý bul
            var user = await _userManager.GetUserAsync(User);

            // Güncel istatistikleri hesapla
            var userTasks = await _context.Tasks
                .Where(t => t.UserId == user.Id)
                .ToListAsync();

            var total = userTasks.Count;
            var completed = userTasks.Count(t => t.IsCompleted);
            var today = DateTime.Today;
            var todayTasks = userTasks.Where(t => t.DueDate.Date == today).ToList();
            var todayCompleted = todayTasks.Count(t => t.IsCompleted);

            double completionRate = total == 0 ? 0 : (completed * 100.0) / total;
            double todayCompletionRate = todayTasks.Count == 0 ? 0 : (todayCompleted * 100.0) / todayTasks.Count;

            return new JsonResult(new
            {
                success = true,
                taskId = id,
                isCompleted = task.IsCompleted,
                completionRate = completionRate,
                completedTasks = completed,
                totalTasks = total,
                todayCompleted = todayCompleted,
                todayTotal = todayTasks.Count,
                todayCompletionRate = todayCompletionRate
            });
        }



        public async Task<IActionResult> OnPostDeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return new JsonResult(new { success = false, message = "Görev bulunamadý." });

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            // Güncel istatistikleri hesapla
            var user = await _userManager.GetUserAsync(User);
            var userTasks = await _context.Tasks
                .Where(t => t.UserId == user.Id)
                .ToListAsync();

            var total = userTasks.Count;
            var completed = userTasks.Count(t => t.IsCompleted);
            var today = DateTime.Today;
            var todayTasks = userTasks.Where(t => t.DueDate.Date == today).ToList();
            var todayCompleted = todayTasks.Count(t => t.IsCompleted);

            double completionRate = total == 0 ? 0 : (completed * 100.0) / total;
            double todayCompletionRate = todayTasks.Count == 0 ? 0 : (todayCompleted * 100.0) / todayTasks.Count;

            return new JsonResult(new
            {
                success = true,
                completionRate = completionRate,
                completedTasks = completed,
                totalTasks = total,
                todayCompleted = todayCompleted,
                todayTotal = todayTasks.Count,
                todayCompletionRate = todayCompletionRate
            });
        }

        private async Task LoadTasks()
        {
            var user = await _userManager.GetUserAsync(User);
            Kullanici = await _userManager.GetUserAsync(User);
            if (user == null) return;

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var endOfWeek = today.AddDays(7);

            // TÜM görevleri al (geçmiþ ve gelecek)
            var userTasks = await _context.Tasks
                .Where(t => t.UserId == user.Id)
                .OrderBy(t => t.DueDate)
                .ThenBy(t => t.CreatedAt)
                .ToListAsync();

            // Debug için console'a yazdýr (development'da görünür)
            Console.WriteLine($"Toplam görev: {userTasks.Count}");
            Console.WriteLine($"Tamamlanan görev: {userTasks.Count(t => t.IsCompleted)}");

            // Filtrelenmiþ listeler
            TodayTasks = userTasks.Where(t => t.DueDate.Date == today).ToList();
            TomorrowTasks = userTasks.Where(t => t.DueDate.Date == tomorrow).ToList();
            ThisWeekTasks = userTasks.Where(t => t.DueDate.Date >= today && t.DueDate.Date <= endOfWeek).ToList();

            // Ýstatistikleri hesapla
            var todayTasks = userTasks.Where(t => t.DueDate.Date == today).ToList();

            Stats.TotalTasks = userTasks.Count;
            Stats.CompletedTasks = userTasks.Count(t => t.IsCompleted);
            Stats.TodayTotalTasks = todayTasks.Count;
            Stats.TodayCompletedTasks = todayTasks.Count(t => t.IsCompleted);

            // Debug: Eðer CompletionRate NaN ise 0 yap
            if (double.IsNaN(Stats.CompletionRate))
            {
                Stats.CompletedTasks = 0;
                Stats.TotalTasks = 0;
            }
        }
    }
}