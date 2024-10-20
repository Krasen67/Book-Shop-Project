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
                UserManager userManager = new UserManager(new UserDBManager());
                AccountService accountService = new AccountService(new AccountServiceDBManager());


                bool isUsernameExists = accountService.CheckUsernameExistance(User.username);
                bool isEmailExists = accountService.CheckEmailExistance(User.email);

                if (!isUsernameExists && !isEmailExists)
                {
                    string password = accountService.HashPassword(User.password);
                    userManager.InsertUser(User.username, User.email, password);

                    TempData["SuccessMessage"] = "Registration successful! Please log in.";
                    return new RedirectToPageResult("/LogIn");
                }
                else
                {
                    if (isUsernameExists && isEmailExists)
                    {
                        ViewData["BackendError"] = "A user with these credentials already exists.";
                    }
                    else if (isUsernameExists)
                    {
                        ViewData["BackendError"] = "Username is already used.";
                    }
                    else if (isEmailExists)
                    {
                        ViewData["BackendError"] = "Email is already used.";
                    }

                    return Page();
                }
            }



        }
    }
}
