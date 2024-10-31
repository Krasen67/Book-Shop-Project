using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class UserManager
    {
        private IUserDBManager _userDBManager;

        public UserManager(IUserDBManager userDBManager)
        {
            _userDBManager = userDBManager;
        }

        public void InsertUser(string username,string email,string hashedPassword)
        {
            _userDBManager.InsertUser(username,email,hashedPassword);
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
            _userDBManager.InsertUserAddress(userId,address);
        }
        public void UpdateUserDetails(int userId, string newUsername, string newEmail, string newAddress)
        {
            _userDBManager.UpdateUserDetails(userId,newUsername,newEmail,newAddress);
        }
        public List<User> GetAllUsers()
        {
            return _userDBManager.GetAllUsers();
        }

    }
}
