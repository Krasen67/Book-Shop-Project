using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public Model.RegisterDTO User { get; set; }
        public void OnGet()
        {
        }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                TempData["SuccessMessage"] = "Registration failed! Please try again.";
                return Page();
            }
            else
            {
                TempData["SuccessMessage"] = "Registration successful! Please log in.";
                return new RedirectToPageResult("/LogIn");
            }
        }
    }
}
