using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using EntityClassesLayer.Exceptions;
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
        public void InsertUserAddress(User user)
        {
                _userDBManager.InsertUserAddress(user);
        }
        public void UpdateUserDetails(User user)
        {
            _userDBManager.UpdateUserDetails(user);
        }
        public List<User> GetAllActiveUsers()
        {
            return _userDBManager.GetAllActiveUsers();
        }
        public List<User> GetAllInactiveUsers()
        {
            return _userDBManager.GetAllInactiveUsers();
        }
        public bool IsUserAdmin(User user)
        {
            return _userDBManager.IsUserAdmin(user);
        }
        public void InsertInAdminTable(User user)
        {
            if (IsUserAdmin(user) == false)
            {
                _userDBManager.InsertInAdminTable(user);
            }
            else
            {
                throw new UserExceptions("User is already an admin!");
            }
        }
        public void RemoveFromAdminTable(User user)
        {
            _userDBManager.RemoveFromAdminTable(user);
        }
        public void InsertInCustomerTable(User user)
        {
            if (IsUserAdmin(user) == true)
            {
                _userDBManager.InsertInCustomerTable(user);
            }
            else
            {
                throw new UserExceptions("User is already a customer!");
            }
        }
        public void RemoveFromCustomerTable(User user)
        {
            _userDBManager.RemoveFromCustomerTable(user);
        }
        public void DeleteUser(User user)
        {
            _userDBManager.DeleteUser(user);
        }
    }
}
