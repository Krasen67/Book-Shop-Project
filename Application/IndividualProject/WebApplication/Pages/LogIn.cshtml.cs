using DataAccessLayer;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    public class LogInModel : PageModel
    {
        [BindProperty]
        public Model.LoginDTO User {get; set;}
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
                CredentialService accountService=new CredentialService(new CredentialServiceDBManager());
                UserManager userManager = new UserManager(new UserDBManager());

                bool usernameExists = accountService.CheckUsernameExistance(User.username);
                bool passwordCorrect = accountService.CheckHashedPassword(User.password, accountService.GetPasswordByUsername(User.username));
                
                if (usernameExists && passwordCorrect)
                {
                    User user = userManager.GetUserByUsername(User.username);
                    List<Claim> claims = new List<Claim>
                    {
                        new Claim("ID", user.getId().ToString()),
                        new Claim("username", user.GetUsername()),
                        new Claim(ClaimTypes.Name, user.GetUsername())
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));

                    TempData["SuccessMessage"] = "Log in successful!";
                    return RedirectToPage("/Index");
                }else if(!usernameExists & !passwordCorrect)
                {
                    ViewData["BackendError"] = "Incorrect credentials.";
                }
                else if(!usernameExists)
                {
                    ViewData["BackendError"] = "Incorrect username.";
                }
                else if(!passwordCorrect)
                {
                    ViewData["BackendError"] = "Incorrect password.";
                }



                return Page();
                
            }
        }
    }
}
