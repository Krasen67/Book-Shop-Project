using EntityClassesLayer;
using EntityClassesLayer.Enums;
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
            CredentialMockService credential = new CredentialMockService();
            CredentialService credentialService = new CredentialService(credential);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());

            User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());


            credential.AddUser(user);
            credential.AddUser(user2);

            Assert.IsTrue(credentialService.CheckUsernameExistance(user2.GetUsername()));
        
        }
        [TestMethod]
        public void CheckEmailExistanceTest()
        {
            CredentialMockService credential = new CredentialMockService();
            CredentialService credentialService = new CredentialService(credential);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());

            User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());


            credential.AddUser(user);
            credential.AddUser(user2);

            Assert.IsTrue(credentialService.CheckEmailExistance(user2.GetEmail()));

        }
        [TestMethod]
        public void GetPasswordByUsername()
        {
            CredentialMockService credential = new CredentialMockService();
            CredentialService credentialService = new CredentialService(credential);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());

            User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());


            credential.AddUser(user);
            credential.AddUser(user2);

            Assert.AreEqual(credentialService.GetPasswordByUsername(user2.GetUsername()), "123");
        }
    }
}
