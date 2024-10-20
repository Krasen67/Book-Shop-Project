using DataAccessLayer;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using LogicLayer;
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
                AccountService accountService=new AccountService(new AccountServiceDBManager());

                if (accountService.CheckUsernameExistance(User.username) == true && accountService.CheckHashedPassword(User.password, accountService.GetPasswordByUsername(User.username)))
                {
                    //List<Claim> claims = new List<Claim>
                    //{
                    //    new Claim("ID", user.getId().ToString()),
                    //    new Claim("username", user.GetUsername()),
                    //    new Claim(ClaimTypes.Name, user.GetUsername())
                    //};

                    TempData["SuccessMessage"] = "Log in successful!";
                    return RedirectToPage("/Index");
                }
                else if(accountService.CheckUsernameExistance(User.username) == false)
                {
                    ModelState.AddModelError(string.Empty, "Incorrect username.");
                }else if(accountService.CheckHashedPassword(User.password, accountService.GetPasswordByUsername(User.username))==false)
                {
                    ModelState.AddModelError(string.Empty, "Incorrect password.");
                }



                return Page();
                
            }
        }
    }
}
