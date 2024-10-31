using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IUserDBManager
    {
        public void InsertUser(string username,string email,string hashedPassword);
        public User GetUserByUsername(string username);
        public User GetUserById(int userId);
        public void InsertUserAddress(int userId, string address);
        public void UpdateUserDetails(int userId, string newUsername, string newEmail, string newAddress);
        public List<User> GetAllUsers();
    }
}
