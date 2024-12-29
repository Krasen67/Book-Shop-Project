using DataAccessLayer;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using WebApplication.Model;
using LogicLayer.Managers;

namespace WebApplication.Pages
{
    public class LogInModel : PageModel
    {
        private readonly CredentialService _credentialService;
        private readonly UserManager _userManager;

        [BindProperty]
        public Model.LoginDTO User {get; set;}

        public LogInModel(CredentialService credentialService,UserManager userManager)
        {
            User = new Model.LoginDTO();
            _credentialService = credentialService;
            _userManager = userManager;
        }
        public void OnGet()
        {
            if (Request.Cookies.ContainsKey(nameof(User.username)))
            {
                User.username = Request.Cookies[nameof(User.username)];
            }
        }
        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            else
            {
                bool usernameExists = _credentialService.CheckUsernameExistance(User.username);
                bool passwordCorrect = _credentialService.CheckHashedPassword(User.password, _credentialService.GetPasswordByUsername(User.username));
                
                if (usernameExists && passwordCorrect)
                {
                    if (User.IsRememberMe)
                    {
                        CookieOptions cookieOptions = new CookieOptions();
                        cookieOptions.Expires = DateTime.Now.AddDays(3);
                        Response.Cookies.Append(nameof(User.username), User.username, cookieOptions);
                    }

                    User user = _userManager.GetUserByUsername(User.username);
                    if (user.GetStatus() == "Inactive")
                    {
                        ViewData["BackendError"] = "This account has been deleted by the moderators. Create a new one!";
                        return Page();
                    }
                    else
                    {
                        List<Claim> claims = new List<Claim>
                    {
                        new Claim("ID", user.getId().ToString()),
                        new Claim("username", user.GetUsername()),
                        new Claim(ClaimTypes.Name, user.GetUsername())
                    };

                        if (_userManager.IsUserAdmin(user) == true)
                        {
                            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));

                            TempData["SuccessMessage"] = "Log in successful!";
                            return new RedirectToPageResult("/Products");
                        }
                        else
                        {
                            claims.Add(new Claim(ClaimTypes.Role, "User"));
                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));

                            TempData["SuccessMessage"] = "Log in successful!";
                            return new RedirectToPageResult("/Index");
                        }
                    }
                      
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
