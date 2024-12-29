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
        void InsertUser(User user);
        User GetUserByUsername(string username);
        User GetUserById(int userId);
        void InsertUserAddress(User user);
        void UpdateUserDetails(User user);
        List<User> GetAllActiveUsers();
        List<User> GetAllInactiveUsers();
        bool IsUserAdmin(User user);
        void InsertInAdminTable(User user);
        void RemoveFromAdminTable(User user);
        void InsertInCustomerTable(User user);
        void RemoveFromCustomerTable(User user);
        void DeleteUser(User user);
    }
}
