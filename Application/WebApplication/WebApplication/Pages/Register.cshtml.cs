using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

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
                UserManager userManager=new UserManager(new UserDBManager());
                AccountService accountService = new AccountService(new AccountServiceDBManager());


                if (accountService.CheckUsernameExistance(User.username) == false || accountService.CheckEmailExistance(User.email)==false)
                {
                    string password = accountService.HashPassword(User.password);
                    userManager.InsertUser(User.username, User.email, password);


                    TempData["SuccessMessage"] = "Registration successful! Please log in.";
                    return new RedirectToPageResult("/LogIn");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "A user with these credentials already exists.");
                }


                return Page();


            }
        }
    }
}
