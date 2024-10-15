using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class AccountService
    {
        public AccountService() { }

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
    }
}
