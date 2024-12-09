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
    public class OrderManagerTest
    {
        [TestMethod]
        public void InsertOrder()
        {
            OrderManager orderManager = new OrderManager(new OrderManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);
            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            CartItem orderedProducts = new CartItem(book, 30);
            CartItem orderedProducts2 = new CartItem(audioBook, 30);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            List<CartItem> products = new List<CartItem>();
            products.Add(orderedProducts);
            products.Add(orderedProducts2);


            Order order = new Order(user, products, user.GetAddress(),DateTime.Now);
            Order order2 = new Order(user, products, user.GetAddress(), DateTime.Now);

            orderManager.InsertOrder(order);
            orderManager.InsertOrder(order2);

            Assert.AreEqual(orderManager.GetOrdersByUserId(user).Count,2);
        }
        [TestMethod]
        public void GetOrdersByUserId()
        {
            OrderManager orderManager = new OrderManager(new OrderManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);
            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            CartItem cartItem = new CartItem(book, 30);
            CartItem cartItem2 = new CartItem(audioBook, 30);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            List<CartItem> cartItems = new List<CartItem>();
            cartItems.Add(cartItem);
            cartItems.Add(cartItem2);

            Order order = new Order(user, cartItems, user.GetAddress(), DateTime.Now);

            orderManager.InsertOrder(order);


            Assert.AreEqual(orderManager.GetOrdersByUserId(user).Count, 1);
        }
        [TestMethod]
        public void GetTotalOrderedAudiobooksTest()
        {
            OrderManager orderManager = new OrderManager(new OrderManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);
            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            CartItem cartItem = new CartItem(book, 30);
            CartItem cartItem2 = new CartItem(audioBook, 30);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");
            User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN");


            List<CartItem> cartItems = new List<CartItem>();
            cartItems.Add(cartItem);

            List<CartItem> cartItems2 = new List<CartItem>();
            cartItems.Add(cartItem2);

            Order order = new Order(user, cartItems, user.GetAddress(), DateTime.Now);
            Order order2 = new Order(user2, cartItems2, user2.GetAddress(), DateTime.Now);


            orderManager.InsertOrder(order);
            orderManager.InsertOrder(order2);


            Assert.AreEqual(orderManager.GetTotalOrderedAudiobooks(), 1);
        }
        [TestMethod]
        public void GetTotalOrderedBooksTest()
        {
            OrderManager orderManager = new OrderManager(new OrderManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);
            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            CartItem cartItem = new CartItem(book, 30);
            CartItem cartItem2 = new CartItem(audioBook, 30);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");
            User user2 = new User(2, "Krasen", "krasen@gmail.com", "123", "5653EN");


            List<CartItem> cartItems = new List<CartItem>();
            cartItems.Add(cartItem);

            List<CartItem> cartItems2 = new List<CartItem>();
            cartItems.Add(cartItem2);

            Order order = new Order(user, cartItems, user.GetAddress(), DateTime.Now);
            Order order2 = new Order(user2, cartItems2, user2.GetAddress(), DateTime.Now);


            orderManager.InsertOrder(order);
            orderManager.InsertOrder(order2);


            Assert.AreEqual(orderManager.GetTotalOrderedBooks(), 1);
        }
    }
}
