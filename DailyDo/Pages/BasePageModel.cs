using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using DailyDo.Models;
using Microsoft.AspNetCore.Authorization;

namespace DailyDo.Pages
{
    [Authorize]
    public class BasePageModel : PageModel
    {
        protected readonly UserManager<User> _userManager;

        public BasePageModel(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        protected async Task SetBaseColor()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null && !string.IsNullOrEmpty(user.BaseColor))
            {
                ViewData["BaseColor"] = user.BaseColor;
            }
            else
            {
                ViewData["BaseColor"] = "#3b82f6";
            }
        }
    }
}