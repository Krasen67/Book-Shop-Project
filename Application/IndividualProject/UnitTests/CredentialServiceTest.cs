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
        //[TestMethod]
        //public void CheckUsernameExistanceTest()
        //{
        //    CredentialService credentialService = new CredentialService(new CredentialServiceMockClass());

        //    User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

        //    User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN");

        //    List<User> users = new List<User>();
        //    users.Add(user2);
        //    users.Add(user);

        //    bool existanceFound=false;

        //    foreach (User user1 in users)
        //    {
        //        if (user1.GetUsername() == user.GetUsername())
        //        {
        //            existanceFound = credentialService.CheckUsernameExistance(user1.GetUsername(),users);
        //        }
        //    }
            
        //    Assert.IsTrue(existanceFound);
        //}
    }
}
