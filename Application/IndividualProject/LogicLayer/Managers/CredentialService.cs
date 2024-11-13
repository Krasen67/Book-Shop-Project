using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;

namespace LogicLayer.Managers
{
    public class CredentialService
    {
        ICredentialServiceDBManager dbManager;

        public CredentialService(ICredentialServiceDBManager accountServiceDBManager)
        {
            dbManager = accountServiceDBManager;
        }

        public string HashPassword(string password)
        {
            string hasedPassword = BCrypt.Net.BCrypt.EnhancedHashPassword(password, 13);
            return hasedPassword;
        }
        public bool CheckHashedPassword(string password, string hashedPassword)
        {
            try
            {
                if (BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }
        public bool CheckUsernameExistance(string username)
        {
            return dbManager.CheckNameExistance(username);
        }
        public bool CheckEmailExistance(string email)
        {
            return dbManager.CheckEmailExistance(email);
        }
        public string GetPasswordByUsername(string username)
        {
            return dbManager.GetPasswordByUsername(username);
        }
    }
}
