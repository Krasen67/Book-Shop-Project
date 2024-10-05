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
                return Page();
            }
            else
            {
                return new RedirectToPageResult("/LogIn");
            }
        }
    }
}
