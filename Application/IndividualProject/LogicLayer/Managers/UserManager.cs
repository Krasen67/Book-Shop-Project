using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Managers
{
    public class UserManager
    {
        private IUserDBManager _userDBManager;

        public UserManager(IUserDBManager userDBManager)
        {
            _userDBManager = userDBManager;
        }

        public void InsertUser(User user)
        {
            _userDBManager.InsertUser(user);
        }
        public User GetUserByUsername(string username)
        {
            return _userDBManager.GetUserByUsername(username);
        }
        public User GetUserById(int userId)
        {
            return _userDBManager.GetUserById(userId);
        }
        public void InsertUserAddress(int userId, string address)
        {
            _userDBManager.InsertUserAddress(userId, address);
        }
        public void UpdateUserDetails(User user)
        {
            _userDBManager.UpdateUserDetails(user);
        }
        public List<User> GetAllUsers()
        {
            return _userDBManager.GetAllUsers();
        }
        public bool IsUserAdmin(int userId)
        {
            return _userDBManager.IsUserAdmin(userId);
        }

    }
}
