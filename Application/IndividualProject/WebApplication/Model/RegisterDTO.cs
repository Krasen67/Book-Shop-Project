using System.ComponentModel.DataAnnotations;

namespace WebApplication.Model
{
    public class RegisterDTO
    {
        public RegisterDTO()
        {

        }

        public RegisterDTO(string email, string username, string password)
        {
            this.password = password;
        }

        [Required(ErrorMessage = "Email is required.")]
        public string email { get; set; }
        [Required(ErrorMessage = "Username is required.")]
        public string username { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string password { get; set; }
    }
}
