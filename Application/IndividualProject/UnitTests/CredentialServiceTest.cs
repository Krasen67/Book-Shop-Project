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
    public class CredentialServiceTest
    {
        [TestMethod]
        public void CheckUsernameExistanceTest()
        {
            CredentialService credentialService = new CredentialService(new CredentialServiceMockClass());
            CredentialServiceMockClass credential = new CredentialServiceMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN");


            credential.AddUser(user);
            credential.AddUser(user2);

            credentialService.CheckUsernameExistance(user.GetUsername());

            Assert.IsTrue(credential.CheckNameExistance(user2.GetUsername()));
        
        }
        [TestMethod]
        public void CheckEmailExistanceTest()
        {
            CredentialService credentialService = new CredentialService(new CredentialServiceMockClass());
            CredentialServiceMockClass credential = new CredentialServiceMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN");


            credential.AddUser(user);
            credential.AddUser(user2);

            credentialService.CheckEmailExistance(user.GetEmail());

            Assert.IsTrue(credential.CheckEmailExistance(user2.GetEmail()));

        }
        [TestMethod]
        public void GetPasswordByUsername()
        {
            CredentialService credentialService = new CredentialService(new CredentialServiceMockClass());
            CredentialServiceMockClass credential = new CredentialServiceMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN");


            credential.AddUser(user);
            credential.AddUser(user2);

            credentialService.GetPasswordByUsername(user.GetUsername());

            Assert.AreEqual(credential.GetPasswordByUsername(user2.GetUsername()), "123");

        }
    }
}
