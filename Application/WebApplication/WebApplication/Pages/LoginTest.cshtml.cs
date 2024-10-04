using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication.Pages
{
    public class LoginTestModel : PageModel
    {
        [BindProperty]
        public Model.User User { get; set; }
        public void OnGet()
        {
        }
        public IActionResult OnPostLogin() 
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            else
            {
                return new RedirectToPageResult("/Index");
            }
        }
    }
}
