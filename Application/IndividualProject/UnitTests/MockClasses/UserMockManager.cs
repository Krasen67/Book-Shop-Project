using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.MockClasses
{
    public class UserMockManager : IUserDBManager
    {
        private List<User> _users = new List<User>();
        private List<User> InactiveUsers = new List<User>();
        private List<User> admins = new List<User>();
        private List<User> customers = new List<User>();
        public List<User> GetAllUsers()
        {
            return _users;
        }

        public User GetUserById(int userId)
        {
            foreach (User user in _users)
            {
                if(user.getId() == userId)
                {
                    return user;
                }
            }
            return null;
        }

        public User GetUserByUsername(string username)
        {
            foreach (User user in _users)
            {
                if (user.GetUsername() == username)
                {
                    return user;
                }
            }
            return null;
        }

        public void InsertUser(User user)
        {
            _users.Add(user);
        }
        public void InsertInactiveUser(User user)
        {
            InactiveUsers.Add(user);
        }

        public void InsertUserAddress(User user)
        {
            foreach (User user1 in _users)
            {
                if (user1.getId() == user.getId())
                {
                    _users.Remove(user1);
                    User userWithUpdatedAddress = new User(user1.getId(), user1.GetUsername(), user1.GetEmail(), user1.GetPassword(), user.GetAddress(),user1.GetStatus());
                    _users.Add(userWithUpdatedAddress);
                    break;
                }
            }
        }
        public void InsertAdminUser(User user)
        {
            admins.Add(user);
        }
        public bool IsUserAdmin(User user)
        {
            foreach (User user1 in admins)
            {
                if (user1.getId() == user.getId())
                {
                    if (admins.Contains(user))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public void UpdateUserDetails(User user)
        {
            foreach (User user1 in _users)
            {
                if (user.getId() == user1.getId())
                {
                    _users.Remove(user1);
                    User editedUser = new User(user.getId(), user.GetUsername(), user.GetEmail(), user.GetPassword(), user.GetAddress(), user.GetStatus());
                    _users.Add(editedUser);
                    break;
                }
            }
        }

        public void InsertInAdminTable(User user)
        {
            admins.Add(user);
        }

        public void RemoveFromAdminTable(User user)
        {
            admins.Remove(user);
        }
        public List<User> GetAdmins()
        {
            return admins;
        }
        public List<User> GetCustomers()
        {
            return customers;
        }

        public void InsertInCustomerTable(User user)
        {
            customers.Add(user);
        }

        public void RemoveFromCustomerTable(User user)
        {
            customers.Remove(user);
        }

        public void DeleteUser(User user)
        {
            user.MakeInactive();
        }

        public List<User> GetAllActiveUsers()
        {
            return _users;
        }

        public List<User> GetAllInactiveUsers()
        {
            return InactiveUsers;
        }
    }
}
