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

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", null);

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetAllUsers().Count(), 1);
        }
        [TestMethod]
        public void GetUserByUsernameTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN",null);

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetUserByUsername("Krasen").getId(), 1);
        }
        [TestMethod]
        public void GetAllUsersTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", null);

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetAllUsers().Count, 1);
        }
        [TestMethod]
        public void GetUserByIdTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN",null);

            userManager.InsertUser(user);

            Assert.AreEqual(userManager.GetUserById(1).getId(), 1);
        }
        [TestMethod]
        public void InsertUserAddressTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123",null, null);

            userManager.InsertUser(user);
            userManager.InsertUserAddress(user);

            Assert.AreEqual<string>(userManager.GetUserById(1).GetAddress(),"5653EN");
        }
        [TestMethod]
        public void UpdateUserAddressTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123","5653EN", null);

            User user1 = new User(1, "Krasen", "krasen@gmail.com", "123", "Eindhoven", null);


            userManager.InsertUser(user);
            userManager.UpdateUserDetails(user1);

            Assert.AreEqual<string>(userManager.GetUserById(1).GetAddress(),"Eindhoven");
        }
        //[TestMethod]
        //public void IsUserAdminTest()
        //{
        //    UserManager userManager = new UserManager(new UserManagerMockClass());

        //    User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

        //    User user1 = new User(1, "Krasen", "krasen@gmail.com", "123", "Eindhoven");


        //    userManager.InsertUser(user);
        //    userManager.UpdateUserDetails(user1);

        //    Assert.AreEqual<string>(userManager.GetUserById(1).GetAddress(), "Eindhoven");
        //}
    }
}
