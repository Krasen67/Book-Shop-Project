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
        public void InsertUser(User user);
        public User GetUserByUsername(string username);
        public User GetUserById(int userId);
        public void InsertUserAddress(int userId, string address);
        public void UpdateUserDetails(User user);
        public List<User> GetAllUsers();
        public bool IsUserAdmin(int userId);
    }
}
