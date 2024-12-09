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
            UserManager userManager=new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetUserById(1).getId(), 1);
        }
        [TestMethod]
        public void GetUserByUsernameTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetUserByUsername("Krasen").getId(), 1);
        }
        [TestMethod]
        public void GetAllUsersTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetAllUsers().Count, 1);
        }
        [TestMethod]
        public void GetUserByIdTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetUserById(1).GetUsername(), "Krasen");
        }
        [TestMethod]
        public void InsertUserAddressTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertUser(user);
            userManager.InsertUserAddress(user);

            Assert.AreEqual<string>(userManager.GetUserById(1).GetAddress(),"5653EN");
        }
        [TestMethod]
        public void UpdateUserAddressTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123","5653EN");

            User user1 = new User(1, "Krasen", "krasen@gmail.com", "123", "Eindhoven");


            userManager.InsertUser(user);
            userManager.UpdateUserDetails(user1);

            Assert.AreEqual<string>(userManager.GetUserById(1).GetAddress(),"Eindhoven");
        }
        [TestMethod]
        public void InsertAdminUserTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());
            UserManagerMockClass userManagerMock = new UserManagerMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertInAdminTable(user);
            userManagerMock.InsertInAdminTable(user);

            Assert.IsTrue(userManagerMock.GetAdmins().Contains(user));
        }
        [TestMethod]
        public void IsUserAdminTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());
            UserManagerMockClass userManagerMock = new UserManagerMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertInAdminTable(user);
            userManager.InsertInAdminTable(user);

            Assert.AreEqual(userManager.IsUserAdmin(user),true);
        }
        [TestMethod]
        public void RemoveFromAdminTableTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());
            UserManagerMockClass userManagerMock = new UserManagerMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertInAdminTable(user);
            userManager.InsertInAdminTable(user);

            userManager.RemoveFromAdminTable(user);
            userManager.RemoveFromAdminTable(user);

            Assert.AreEqual(userManagerMock.GetAdmins().Count,0);
        }
        [TestMethod]
        public void InsertCustomerUserTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());
            UserManagerMockClass userManagerMock = new UserManagerMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertInCustomerTable(user);
            userManagerMock.InsertInCustomerTable(user);

            Assert.IsTrue(userManagerMock.GetCustomers().Contains(user));
        }
        [TestMethod]
        public void RemoveFromCustomersTableTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());
            UserManagerMockClass userManagerMock = new UserManagerMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertInCustomerTable(user);
            userManager.InsertInCustomerTable(user);

            userManager.RemoveFromCustomerTable(user);
            userManager.RemoveFromCustomerTable(user);

            Assert.AreEqual(userManagerMock.GetCustomers().Count, 0);
        }
        [TestMethod]
        public void DeleteUserTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            userManager.InsertUser(user);

            userManager.DeleteUser(user);

            Assert.AreEqual(userManager.GetAllUsers().Count, 0);
        }
    }
}
