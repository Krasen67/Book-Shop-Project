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
    public class OrderManagerTest
    {
        [TestMethod]
        public void InsertOrder()
        {
            OrderManager orderManager = new OrderManager(new OrderMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Horror.ToString(), 3, Status.Inactive.ToString());

            int product2Id = 2;

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), product2Id, "Audio book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Inactive.ToString());

            CartItem orderedProducts = new CartItem(book, 30);
            CartItem orderedProducts2 = new CartItem(audioBook, 30);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());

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
            OrderManager orderManager = new OrderManager(new OrderMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Horror.ToString(), 3, Status.Inactive.ToString());

            int product2Id = 2;

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), product2Id, "Audio book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Inactive.ToString());

            CartItem cartItem = new CartItem(book, 30);
            CartItem cartItem2 = new CartItem(audioBook, 30);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN", Status.Active.ToString());

            List<CartItem> cartItems = new List<CartItem>();
            cartItems.Add(cartItem);
            cartItems.Add(cartItem2);

            Order order = new Order(user, cartItems, user.GetAddress(), DateTime.Now);

            orderManager.InsertOrder(order);


            Assert.AreEqual(orderManager.GetOrdersByUserId(user).Count, 1);
        }

    }
}
