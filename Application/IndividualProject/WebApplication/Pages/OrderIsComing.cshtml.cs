using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication.Pages
{
    [Authorize(Roles = "User")]
    public class OrderIsComingModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
