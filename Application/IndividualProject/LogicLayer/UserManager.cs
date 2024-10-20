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

    }
}
