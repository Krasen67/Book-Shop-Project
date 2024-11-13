using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    [Authorize(Roles = "User")]
    public class ProfileModel : PageModel
    {
        [BindProperty]
        public Model.UserDTO currentUser {  get; set; }
        public void OnGet()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            UserDBManager userDBManager = new UserDBManager();
            UserManager userManager = new UserManager(userDBManager);

            User user=userManager.GetUserById(userID);

            currentUser = new Model.UserDTO(user.GetEmail(), user.GetUsername(), user.GetAddress().Trim(), user.GetPassword());

        }
        public IActionResult OnPostSave()
        {
            UserDBManager userDBManager = new UserDBManager();
            UserManager userManager = new UserManager(userDBManager);

            CredentialServiceDBManager accountServiceDBManager = new CredentialServiceDBManager();
            CredentialService accountService = new CredentialService(accountServiceDBManager);

            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User currentUserDetails = userManager.GetUserById(userID);

            // Check if the username or email is being changed
            bool isUsernameChanged = currentUser.username != currentUserDetails.GetUsername();
            bool isEmailChanged = currentUser.email != currentUserDetails.GetEmail();

            // Check if the new username or email exists only if they are changed
            bool isUsernameExists = isUsernameChanged && accountService.CheckUsernameExistance(currentUser.username);
            bool isEmailExists = isEmailChanged && accountService.CheckEmailExistance(currentUser.email);

            if (!isUsernameExists && !isEmailExists)
            {
                User user=new User(userID,currentUser.username,currentUser.email,currentUser.password,currentUser.address);
                userManager.UpdateUserDetails(user);
                ViewData["SuccessMessage"] = "Credentials changed successfully!";
                return Page();
            }
            else
            {
                // Provide specific feedback based on which checks failed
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
