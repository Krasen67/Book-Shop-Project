using DataAccessLayer;
using EntityClassesLayer;
using EntityClassesLayer.Enums;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly CredentialService _credentialService;
        private readonly UserManager _userManager;

        [BindProperty]
        public Model.RegisterDTO User { get; set; }

        public RegisterModel(CredentialService credentialService, UserManager userManager)
        {
            _credentialService = credentialService;
            _userManager = userManager;
        }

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
                bool isUsernameExists = _credentialService.CheckUsernameExistance(User.username);
                bool isEmailExists = _credentialService.CheckEmailExistance(User.email);

                if (!isUsernameExists && !isEmailExists)
                {
                    string password = _credentialService.HashPassword(User.password);

                    User user = new User(User.username,User.email,password,null,"Active");

                    _userManager.InsertUser(user);
                    _userManager.InsertInCustomerTable(user);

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
