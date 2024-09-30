using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApplication.Model
{
    public class User
    {
        public User()
        {

        }
        public User(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        [Required(ErrorMessage = "Username is required.")]
        public string username {  get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string password { get; set; }
    }
}
