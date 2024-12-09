using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.MockClasses
{
    public class CredentialServiceMockClass : ICredentialServiceDBManager
    {
        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
        }
        public bool CheckEmailExistance(string email)
        {
            foreach (User user in users)
            {
                if (email == user.GetEmail())
                {
                    return true;
                }
            }
            return false;
        }

        public bool CheckNameExistance(string name)
        {
            foreach (User user in users)
            {
                if (name == user.GetUsername())
                {
                    return true;
                }
            }
            return false;
        }

        public string GetPasswordByUsername(string name)
        {
            foreach (User user in users)
            {
                if (name == user.GetUsername())
                {
                   return user.GetPassword();
                }
            }
            return null;
        }
    }
}
