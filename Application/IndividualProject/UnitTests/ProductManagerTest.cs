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
    public class ProductManagerTest
    {
        [TestMethod]
        public void InsertProductTest()
        {
            ProductManager productManager=new ProductManager(new ProductManagerMockClass());

            Book product = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            productManager.InsertProduct(product);

            Assert.AreEqual(productManager.GetProductById(1).GetId(), 1);    
        }
        [TestMethod]
        public void GetAllProductsTest()
        {
            ProductManager productManager = new ProductManager(new ProductManagerMockClass());

            Book book = new Book(100,"Papercover",1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            productManager.InsertProduct(book);

            Assert.AreEqual(productManager.GetAllProducts().Count, 1);
        }
        [TestMethod]
        public void EditProductTest()
        {
            ProductManager productManager = new ProductManager(new ProductManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            Book editedBook = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3);

            productManager.InsertProduct(book);
            productManager.EditProduct(editedBook);

            Assert.AreEqual<string>(productManager.GetProductById(1).GetGenres().ToString(), "Horror");

        }
        [TestMethod]
        public void DeleteProductTest()
        {
            ProductManager productManager = new ProductManager(new ProductManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);
            
            productManager.InsertProduct(book);

            productManager.DeleteProduct(book);

            Assert.AreEqual(productManager.GetAllProducts().Count, 0);

        }
        [TestMethod]
        public void GetProductByNameTest()
        {
            ProductManager productManager = new ProductManager(new ProductManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            productManager.InsertProduct(book);

            Assert.AreEqual(productManager.GetProductsByName("book").Count,1);
        }
        [TestMethod]
        public void GetProductByIdTest()
        {
            ProductManager productManager = new ProductManager(new ProductManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            productManager.InsertProduct(book);
            productManager.InsertProduct(audioBook);

            Assert.AreEqual(productManager.GetProductById(1).GetTitle(), "Book");

        }
        [TestMethod]
        public void GetProductByGenreTest()
        {
            ProductManager productManager = new ProductManager(new ProductManagerMockClass());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3);

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3);

            productManager.InsertProduct(book);
            productManager.InsertProduct(audioBook);

            Assert.AreEqual(productManager.GetProductsByGenre("Horror").Count, 1);

        }

    }
}
