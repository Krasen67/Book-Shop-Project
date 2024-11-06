using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication.Pages
{
    [Authorize]
    public class OrderIsComingModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
