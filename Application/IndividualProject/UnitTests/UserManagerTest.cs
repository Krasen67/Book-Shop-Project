using EntityClassesLayer;
using LogicLayer.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTests.MockClasses;

namespace UnitTests
{
    [TestClass]
    public class UserManagerTest
    {
        [TestMethod]
        public void InsertUserTest()
        {
            UserManager userManager=new UserManager(new UserMockManager());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetUserById(1).getId(), 1);
        }
        [TestMethod]
        public void GetUserByUsernameTest()
        {
            UserManager userManager = new UserManager(new UserMockManager());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetUserByUsername("Krasen").getId(), 1);
        }
        [TestMethod]
        public void GetUserByIdTest()
        {
            UserManager userManager = new UserManager(new UserMockManager());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetUserById(1).GetUsername(), "Krasen");
        }
        [TestMethod]
        public void InsertUserAddressTest()
        {
            UserManager userManager = new UserManager(new UserMockManager());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertUser(user);
            userManager.InsertUserAddress(user);

            Assert.AreEqual<string>(userManager.GetUserById(1).GetAddress(),"5653EN");
        }
        [TestMethod]
        public void UpdateUserAddressTest()
        {
            UserManager userManager = new UserManager(new UserMockManager());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123","5653EN", "Active");

            User user1 = new User(1, "Krasen", "krasen@gmail.com", "123", "Eindhoven", "Active");


            userManager.InsertUser(user);
            userManager.UpdateUserDetails(user1);

            Assert.AreEqual<string>(userManager.GetUserById(1).GetAddress(),"Eindhoven");
        }
        [TestMethod]
        public void InsertAdminUserTest()
        {
            UserMockManager userManagerMock = new UserMockManager();
            UserManager userManager = new UserManager(userManagerMock);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertInAdminTable(user);

            Assert.IsTrue(userManagerMock.GetAdmins().Contains(user));
        }
        [TestMethod]
        public void IsUserAdminTest()
        {
            UserMockManager userManagerMock = new UserMockManager();
            UserManager userManager = new UserManager(userManagerMock);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertInAdminTable(user);

            Assert.AreEqual(userManager.IsUserAdmin(user),true);
        }
        [TestMethod]
        public void RemoveFromAdminTableTest()
        {
            UserMockManager userManagerMock = new UserMockManager();
            UserManager userManager = new UserManager(userManagerMock);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertInAdminTable(user);

            userManager.RemoveFromAdminTable(user);

            Assert.AreEqual(userManagerMock.GetAdmins().Count,0);
        }
        [TestMethod]
        public void InsertCustomerUserTest()
        {
            UserMockManager userManagerMock = new UserMockManager();
            UserManager userManager = new UserManager(userManagerMock);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertInCustomerTable(user);

            Assert.IsTrue(userManagerMock.GetCustomers().Contains(user));
        }
        [TestMethod]
        public void RemoveFromCustomersTableTest()
        {
            UserMockManager userManagerMock = new UserMockManager();
            UserManager userManager = new UserManager(userManagerMock);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertInCustomerTable(user);

            userManager.RemoveFromCustomerTable(user);

            Assert.AreEqual(userManagerMock.GetCustomers().Count, 0);
        }
        [TestMethod]
        public void DeleteUserTest()
        {
            UserManager userManager = new UserManager(new UserMockManager());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");

            userManager.InsertUser(user);

            userManager.DeleteUser(user);

            Assert.AreEqual(user.GetStatus(),"Inactive");
        }
        [TestMethod]
        public void GetAllActiveUsersTest()
        {
            UserMockManager userMock = new UserMockManager();
            UserManager userManager = new UserManager(userMock);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Active");
            
            userManager.InsertUser(user);

            Assert.IsTrue(userManager.GetAllActiveUsers().Contains(user));
        }
        [TestMethod]
        public void GetAllInactiveUsersTest()
        {
            UserMockManager userMock = new UserMockManager();
            UserManager userManager = new UserManager(userMock);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", "Inactive");

            userMock.InsertInactiveUser(user);

            Assert.IsTrue(userManager.GetAllInactiveUsers().Contains(user));
        }
    }
}
