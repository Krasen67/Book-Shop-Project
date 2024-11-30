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
            CartMockClass cartMockClass = new CartMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            CartItem cartItem = new CartItem(book, 30);


            cart.InsertToCart(user, cartItem);

            cartMockClass.InsertToCart(user,cartItem);

            Assert.AreEqual(cartMockClass.GetItemsInOrder(1).GetProduct().GetId(),1);
        }
        [TestMethod]
        public void GetProductsByUserId()
        {
            Cart cart = new Cart(new CartMockClass());
            CartMockClass cartMockClass = new CartMockClass();

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            CartItem cartItem = new CartItem(book, 30);


            cart.InsertToCart(user, cartItem);

            cartMockClass.InsertToCart(user, cartItem);

            Assert.AreEqual(cart.GetProductsByUserId(user.getId()).Count, 1);
            Assert.AreEqual(cartMockClass.GetItemsInOrder(1).GetProduct().GetId(), 1);
        }
        [TestMethod]
        public void DeleteProductFromCart()
        {
            Cart cart = new Cart(new CartMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            CartItem CartItem = new CartItem(book, 30);


            cart.InsertToCart(user, CartItem);

            cart.DeleteProductFromCart(user,CartItem.GetProduct());

            Assert.AreEqual(cart.GetProductsByUserId(user.getId()).Count, 0);
        }
        [TestMethod]
        public void AddQuantityToProductTest()
        {
            Cart cart = new Cart(new CartMockClass());

            User user = new User(1, "Krasen", "krasen@gmail.com", "123", "5653EN");

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            CartItem cartItem = new CartItem(book, 30);

            CartItem cartItem2 = new CartItem(book, 20);



            cart.InsertToCart(user, cartItem);
            cart.AddQuantityToProduct(user, cartItem2);

            List<CartItem> orderedProductsByUser = cart.GetProductsByUserId(user.getId());

            int quantity = 0;

            foreach (CartItem orderedProduct in orderedProductsByUser)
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
