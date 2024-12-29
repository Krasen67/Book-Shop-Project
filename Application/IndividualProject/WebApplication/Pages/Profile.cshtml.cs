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
        private readonly CredentialService _credentialService;
        private readonly UserManager _userManager;

        [BindProperty]
        public Model.UserDTO currentUser {  get; set; }

        public ProfileModel(CredentialService credentialService, UserManager userManager)
        {
            this._credentialService = credentialService;
            this._userManager = userManager;
        }

        public void OnGet()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User user=_userManager.GetUserById(userID);

            currentUser = new Model.UserDTO(user.GetEmail(), user.GetUsername(), user.GetAddress().Trim(), user.GetPassword());

        }
        public IActionResult OnPostSave()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User currentUserDetails = _userManager.GetUserById(userID);

            // Check if the username or email is being changed
            bool isUsernameChanged = currentUser.username != currentUserDetails.GetUsername();
            bool isEmailChanged = currentUser.email != currentUserDetails.GetEmail();
            bool isAdressChanged = currentUser.address != currentUserDetails.GetAddress();

            // Check if the new username or email exists only if they are changed
            bool isUsernameExists = isUsernameChanged && _credentialService.CheckUsernameExistance(currentUser.username);
            bool isEmailExists = isEmailChanged && _credentialService.CheckEmailExistance(currentUser.email);

            if (!isUsernameExists && !isEmailExists)
            {
                if (currentUser.username == null)
                {
                    ViewData["BackendError"] = "Username cannot be empty.";
                    return Page();
                }
                else if (currentUser.email == null)
                {
                    ViewData["BackendError"] = "Email cannot be empty.";
                    return Page();
                }
                if (isUsernameChanged || isAdressChanged || isEmailChanged)
                {
                    
                    User user = new User(userID, currentUser.username, currentUser.email, currentUserDetails.GetPassword(), currentUser.address,"Active");
                    _userManager.UpdateUserDetails(user);
                    ViewData["SuccessMessage"] = "Credentials changed successfully!";
                    return Page();
                }

            }
            else
            {
                if (isUsernameExists && isEmailExists)
                {
                    ViewData["BackendError"] = "A user with these credentials already exists.";
                    return Page();
                }
                else if (isUsernameExists)
                {
                    ViewData["BackendError"] = "Username is already used.";
                    return Page();
                }
                else if (isEmailExists)
                {
                    ViewData["BackendError"] = "Email is already used.";
                    return Page();
                }
            }
            return Page();
        }

    }
}
