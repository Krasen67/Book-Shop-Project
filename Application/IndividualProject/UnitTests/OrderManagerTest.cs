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

            OrderedProducts orderedProducts = new OrderedProducts(book, 30);
            OrderedProducts orderedProducts2 = new OrderedProducts(audioBook, 30);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            List<OrderedProducts> products = new List<OrderedProducts>();
            products.Add(orderedProducts);
            products.Add(orderedProducts2);


            Order order = new Order(user.getId(), products, user.GetAddress());
            Order order2 = new Order(user.getId(), products, user.GetAddress());

            orderManager.InsertOrder(order);
            orderManager.InsertOrder(order2);

            Assert.AreEqual(orderManager.GetOrdersByUserId(1).Count,2);
        }
        [TestMethod]
        public void GetOrdersByUserId()
        {
            OrderManager orderManager = new OrderManager(new OrderManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);
            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            OrderedProducts orderedProducts = new OrderedProducts(book, 30);
            OrderedProducts orderedProducts2 = new OrderedProducts(audioBook, 30);

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            List<OrderedProducts> products = new List<OrderedProducts>();
            products.Add(orderedProducts);
            products.Add(orderedProducts2);

            Order order = new Order(user.getId(), products, user.GetAddress());

            orderManager.InsertOrder(order);


            Assert.AreEqual(orderManager.GetOrdersByUserId(1).Count, 1);
        }
    }
}
