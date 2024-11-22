using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class User
    {
        private int id;
        private string username;
        private string password;
        private string email;
        private string address;

        public User(int? id, string? username, string? email, string? password,string? address)
        {
            this.id = id.Value;
            this.username = username;
            this.email = email;
            this.password = password;
            this.address = address;
        }
        public User(string? username, string? email, string? password, string? address)
        {
            this.username = username;
            this.email = email;
            this.password = password;
            this.address = address;
        }

        public int getId() { return id; }   
        public string GetUsername() { return username; }
        public string GetPassword() { return password; }
        public string GetEmail() { return email; }
        public string GetAddress() { return address; }
    }
}
