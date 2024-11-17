using EntityClassesLayer;
using LogicLayer.Algorithm;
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
    public class RecommendationAlgorithmTest
    {
        [TestMethod]
        public void GetAllOtherUsersTest()
        {
            UserManager userManager = new UserManager(new UserManagerMockClass());
            OrderManager orderManager= new OrderManager(new OrderManagerMockClass());
            ProductManager productManager=new ProductManager(new ProductManagerMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");
            User user2 = new User(2, "Krasen2", "krasen2@gmail.com", "123", "5653EN");
            User user3 = new User(3, "Krasen3", "krasen3@gmail.com", "123", "5653EN");
            User user4 = new User(4, "Krasen4", "krasen4@gmail.com", "123", "5653EN");

            userManager.InsertUser(user);
            userManager.InsertUser(user2);
            userManager.InsertUser(user3);
            userManager.InsertUser(user4);

            Product product = new Product(1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3);
            Product product2 = new Product(2, "Book2", "Krasen", "a", "In_stock", 1000, "Horror", 3);
            Product product3 = new Product(3, "Book3", "Krasen", "a", "In_stock", 1000, "Horror", 3);
            Product product4 = new Product(4, "Book4", "Krasen", "a", "In_stock", 1000, "Horror", 3);

            List<OrderedProducts> orderedProducts = new List<OrderedProducts>();
            OrderedProducts orderedProduct = new OrderedProducts(product, 1);
            orderedProducts.Add(orderedProduct);

            List<OrderedProducts> orderedProducts2 = new List<OrderedProducts>();
            OrderedProducts orderedProduct2 = new OrderedProducts(product2, 1);
            orderedProducts2.Add(orderedProduct);
            orderedProducts2.Add(orderedProduct2);

            List<OrderedProducts> orderedProducts3 = new List<OrderedProducts>();
            OrderedProducts orderedProduct3 = new OrderedProducts(product3, 1);
            orderedProducts2.Add(orderedProduct);
            orderedProducts2.Add(orderedProduct2);
            orderedProducts3.Add(orderedProduct3);

            List<OrderedProducts> orderedProducts4 = new List<OrderedProducts>();
            OrderedProducts orderedProduct4 = new OrderedProducts(product4, 1);
            orderedProducts2.Add(orderedProduct);
            orderedProducts2.Add(orderedProduct2);
            orderedProducts4.Add(orderedProduct3);
            orderedProducts2.Add(orderedProduct4);
          



            Order order = new Order(user.getId(), orderedProducts, user.GetAddress());
            Order order2 = new Order(user2.getId(), orderedProducts2, user2.GetAddress());
            Order order3 = new Order(user3.getId(), orderedProducts3, user3.GetAddress());
            Order order4 = new Order(user4.getId(), orderedProducts4, user4.GetAddress());

            orderManager.InsertOrder(order);
            orderManager.InsertOrder(order2);
            orderManager.InsertOrder(order3);
            orderManager.InsertOrder(order4);



            RecommendationAlgorithm recommendationAlgorithm = new RecommendationAlgorithm(user, userManager, orderManager, productManager);


            Assert.AreEqual(recommendationAlgorithm.GetRecommentedBooks().Count,3);
        }
    }
}
