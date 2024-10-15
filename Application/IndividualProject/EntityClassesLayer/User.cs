using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class User
    {
        private string username;
        private string password;
        private string email;

        public User(string username, string password, string email)
        {
            this.username = username;
            this.password = password;
            this.email = email;
        }

        public string GetUsername() { return username; }
        public string GetPassword() { return password; }
        public string GetEmail() { return email; }
    }
}
