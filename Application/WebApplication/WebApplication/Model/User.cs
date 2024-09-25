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


        public string username {  get; set; }
        public string password { get; set; }
    }
}
