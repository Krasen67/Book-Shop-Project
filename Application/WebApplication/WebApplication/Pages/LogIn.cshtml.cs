using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication.Pages
{
    public class LogInModel : PageModel
    {
        [BindProperty]
        public Model.LoginDTO User {get; set;}
        public bool IsLoginSuccessful { get; set; }
        public void OnGet()
        {
        }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            else
            {
                TempData["SuccessMessage"] = "Log in successful!";
                return RedirectToPage("/Index");
            }
        }
    }
}
