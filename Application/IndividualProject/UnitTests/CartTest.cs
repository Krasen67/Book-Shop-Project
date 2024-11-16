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
    public class CartTest
    {
        [TestMethod]
        public void InsertToCart()
        {
            Cart cart=new Cart(new CartMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            OrderedProducts orderedProducts = new OrderedProducts(book, 30);


            cart.InsertToCart(user.getId(), orderedProducts);

            Assert.AreEqual(cart.GetProductsByUserId(user.getId()).Count, 1);
        }
        [TestMethod]
        public void GetProductsByUserId()
        {
            Cart cart = new Cart(new CartMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            OrderedProducts orderedProducts = new OrderedProducts(book, 30);


            cart.InsertToCart(user.getId(), orderedProducts);

            Assert.AreEqual(cart.GetProductsByUserId(user.getId()).Count, 1);
        }
        [TestMethod]
        public void DeleteProductFromCart()
        {
            Cart cart = new Cart(new CartMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            OrderedProducts orderedProducts = new OrderedProducts(book, 30);


            cart.InsertToCart(user.getId(), orderedProducts);

            cart.DeleteProductFromCart(user.getId(),(int)orderedProducts.GetProduct().GetId());

            Assert.AreEqual(cart.GetProductsByUserId(user.getId()).Count, 0);
        }
        [TestMethod]
        public void AddQuantityToProductTest()
        {
            Cart cart = new Cart(new CartMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            OrderedProducts orderedProducts = new OrderedProducts(book, 30);

            OrderedProducts orderedProducts2 = new OrderedProducts(book, 20);



            cart.InsertToCart(user.getId(), orderedProducts);
            cart.AddQuantityToProduct(user.getId(), orderedProducts2);

            List<OrderedProducts> orderedProductsByUser = cart.GetProductsByUserId(user.getId());

            int quantity = 0;

            foreach (OrderedProducts orderedProduct in orderedProductsByUser)
            {
                if (orderedProduct.GetProduct().GetId() == book.GetId())
                {
                    quantity = orderedProduct.GetQuantity();
                }
            }

            Assert.AreEqual(quantity, 50);

        }
    }
}
