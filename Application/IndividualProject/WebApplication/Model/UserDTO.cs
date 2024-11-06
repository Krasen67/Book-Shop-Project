using System.ComponentModel.DataAnnotations;

namespace WebApplication.Model
{
    public class UserDTO
    {
        [Required(ErrorMessage = "Email is required.")]
        public string email { get; set; }
        [Required(ErrorMessage = "Username is required.")]
        public string username { get; set; }
        [Required(ErrorMessage = "Address is required.")]
        public string address { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string password { get; set; }

        public UserDTO(string email, string username, string address, string password)
        {   this.email = email; 
            this.username = username;
            this.address = address;
            this.password = password;
        }

        public UserDTO()
        {

        }
    }
}
