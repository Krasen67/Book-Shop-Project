using DataAccessLayer;
using EntityClassesLayer;
using EntityClassesLayer.Enums;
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
        public void GetRecommendedBooksTest()
        {
            UserManager userManager = new UserManager(new UserMockManager());
            OrderManager orderManager = new OrderManager(new OrderMockManager());
            ProductManager productManager = new ProductManager(new ProductMockManager());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());
            User user2 = new User(2, "Krasen2", "krasen2@gmail.com", "123", "5653EN", Status.Active.ToString());
            User user3 = new User(3, "Krasen3", "krasen3@gmail.com", "123", "5653EN", Status.Active.ToString());
            User user4 = new User(4, "Krasen4", "krasen4@gmail.com", "123", "5653EN", Status.Active.ToString());

            userManager.InsertUser(user);
            userManager.InsertUser(user2);
            userManager.InsertUser(user3);
            userManager.InsertUser(user4);

            Product product = new Product(1, "Book", "Krasen", "a", "In_stock", 1000, Genres.Horror.ToString(), 3, Status.Active.ToString());
            Product product2 = new Product(2, "Book2", "Krasen", "a", "In_stock", 1000, Genres.Horror.ToString(), 3, Status.Active.ToString());
            Product product3 = new Product(3, "Book3", "Krasen", "a", "In_stock", 1000, Genres.Horror.ToString(), 3, Status.Active.ToString());
            Product product4 = new Product(4, "Book4", "Krasen", "a", "In_stock", 1000, Genres.Horror.ToString(), 3, Status.Active.ToString());

            List<CartItem> cartItems = new List<CartItem>();
            CartItem cartItem = new CartItem(product, 1);
            cartItems.Add(cartItem);

            List<CartItem> cartItems2 = new List<CartItem>();
            CartItem cartItem2 = new CartItem(product2, 1);
            cartItems2.Add(cartItem);
            cartItems2.Add(cartItem2);

            List<CartItem> cartItems3 = new List<CartItem>();
            CartItem cartItem3 = new CartItem(product3, 1);
            cartItems3.Add(cartItem);
            cartItems3.Add(cartItem2);
            cartItems3.Add(cartItem3);

            List<CartItem> cartItems4 = new List<CartItem>();
            CartItem cartItem4 = new CartItem(product4, 1);
            cartItems4.Add(cartItem);
            cartItems4.Add(cartItem2);
            cartItems4.Add(cartItem3);
            cartItems4.Add(cartItem4);




            Order order = new Order(user, cartItems, user.GetAddress(), DateTime.Now);
            Order order2 = new Order(user2, cartItems2, user2.GetAddress(), DateTime.Now);
            Order order3 = new Order(user3, cartItems3, user3.GetAddress(), DateTime.Now);
            Order order4 = new Order(user4, cartItems4, user4.GetAddress(), DateTime.Now);

            orderManager.InsertOrder(order);
            orderManager.InsertOrder(order2);
            orderManager.InsertOrder(order3);
            orderManager.InsertOrder(order4);

            RecommendationAlgorithm recommendationAlgorithm = new RecommendationAlgorithm(orderManager, userManager, user, productManager);


            Assert.AreEqual(recommendationAlgorithm.GetRecommendedBooks().Count, 3);
        }
        [TestMethod]
        public void GetRecommendedBooksWhenEmptyTest()
        {
            UserManager userManager = new UserManager(new UserMockManager());
            OrderManager orderManager = new OrderManager(new OrderMockManager());
            ProductManager productManager = new ProductManager(new ProductMockManager());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());

            RecommendationAlgorithm recommendationAlgorithm = new RecommendationAlgorithm(orderManager, userManager, user, productManager);


            Assert.AreEqual(recommendationAlgorithm.GetRecommendedBooks().Count, 0);
        }
        //[TestMethod]
        //public void GetRecommendedBooksTest_SecondItemIdIs3()
        //{
        //    // Arrange
        //    UserManager userManager = new UserManager(new UserManagerMockClass());
        //    OrderManager orderManager = new OrderManager(new OrderManagerMockClass());
        //    ProductManager productManager = new ProductManager(new ProductManagerMockClass());

        //    User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");
        //    User user2 = new User(2, "Krasen2", "krasen2@gmail.com", "123", "5653EN");
        //    User user3 = new User(3, "Krasen3", "krasen3@gmail.com", "123", "5653EN");
        //    User user4 = new User(4, "Krasen4", "krasen4@gmail.com", "123", "5653EN");

        //    userManager.InsertUser(user);
        //    userManager.InsertUser(user2);
        //    userManager.InsertUser(user3);
        //    userManager.InsertUser(user4);

        //    Product product = new Product(1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3);
        //    Product product2 = new Product(2, "Book2", "Krasen", "a", "In_stock", 1000, "Horror", 3);
        //    Product product3 = new Product(3, "Book3", "Krasen", "a", "In_stock", 1000, "Horror", 3);
        //    Product product4 = new Product(4, "Book4", "Krasen", "a", "In_stock", 1000, "Horror", 3);

        //    List<CartItem> cartItems = new List<CartItem>();
        //    CartItem cartItem = new CartItem(product, 1);
        //    cartItems.Add(cartItem);

        //    List<CartItem> cartItems2 = new List<CartItem>();
        //    CartItem cartItem2 = new CartItem(product2, 1);
        //    cartItems2.Add(cartItem);
        //    cartItems2.Add(cartItem2);

        //    List<CartItem> cartItems3 = new List<CartItem>();
        //    CartItem cartItem3 = new CartItem(product3, 1);
        //    cartItems3.Add(cartItem3);

        //    List<CartItem> cartItems4 = new List<CartItem>();
        //    CartItem cartItem4 = new CartItem(product4, 1);
        //    cartItems4.Add(cartItem4);

        //    Order order = new Order(user, cartItems, user.GetAddress(), DateTime.Now);
        //    Order order2 = new Order(user2, cartItems2, user2.GetAddress(), DateTime.Now);
        //    Order order3 = new Order(user3, cartItems3, user3.GetAddress(), DateTime.Now);
        //    Order order4 = new Order(user4, cartItems4, user4.GetAddress(), DateTime.Now);

        //    orderManager.InsertOrder(order);
        //    orderManager.InsertOrder(order2);
        //    orderManager.InsertOrder(order3);
        //    orderManager.InsertOrder(order4);


        //    RecommendationAlgorithm recommendationAlgorithm = new RecommendationAlgorithm(orderManager, userManager, user, productManager);

        //    Assert.AreEqual(recommendationAlgorithm.GetRecommendedBooks().First(),product2);
        //}

    }
}
