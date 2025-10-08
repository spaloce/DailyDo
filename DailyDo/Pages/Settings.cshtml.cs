using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using DailyDo.Models;
using DailyDo.ViewModels;

namespace DailyDo.Pages
{
    [Authorize]
    public class SettingsModel : BasePageModel
    {
        public SettingsModel(UserManager<User> userManager) : base(userManager)
        {
        }

        [BindProperty]
        public SettingsViewModel Input { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            await SetBaseColor(); // BaseColor'ý ayarla

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Kullanýcý bulunamadý.");
            }

            Input.FullName = user.FullName ?? string.Empty;
            Input.Email = user.Email ?? string.Empty;
            Input.BaseColor = user.BaseColor;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await SetBaseColor(); // BaseColor'ý ayarla

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Kullanýcý bulunamadý.");
            }

            user.FullName = Input.FullName;
            user.Email = Input.Email;
            user.UserName = Input.Email;
            user.BaseColor = Input.BaseColor;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                // Güncellenen rengi hemen ViewData'ya set et
                ViewData["BaseColor"] = Input.BaseColor;
                TempData["SuccessMessage"] = "Ayarlar baþarýyla güncellendi.";
                return RedirectToPage();
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }
    }
}