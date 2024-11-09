using System.ComponentModel.DataAnnotations;

namespace WebApplication.Model
{
    public class LoginDTO
    {
        public LoginDTO()
        {

        }
        public LoginDTO(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        [Required(ErrorMessage = "Username is required.")]
        public string username { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string password { get; set; }
        public bool IsRememberMe { get; set; }

    }
}
