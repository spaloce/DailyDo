using System.ComponentModel.DataAnnotations;

namespace DailyDo.ViewModels
{
    public class SettingsViewModel
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Geçerli bir renk kodu giriniz")]
        public string BaseColor { get; set; } = "#3b82f6";
    }
}