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
            ProductManager productManager=new ProductManager(new ProductMockManager());

            Book product = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Active");

            productManager.InsertProduct(product);

            Assert.AreEqual(productManager.GetProductById(1).GetId(), 1);    
        }
        [TestMethod]
        public void GetAllProductsTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            Book book = new Book(100,"Papercover",1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Active");

            productManager.InsertProduct(book);

            Assert.AreEqual(productManager.GetAllActiveProducts().Count, 1);
        }
        [TestMethod]
        public void EditProductTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Active");

            Book editedBook = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3, "Active");

            productManager.InsertProduct(book);
            productManager.EditProduct(editedBook);

            Assert.AreEqual<string>(productManager.GetProductById(1).GetGenre().ToString(), "Horror");

        }
        [TestMethod]
        public void DeleteProductTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Active");
            
            productManager.InsertProduct(book);

            productManager.DeleteProduct(book);

            Assert.AreEqual(productManager.GetAllActiveProducts().Count, 0);

        }
        [TestMethod]
        public void GetProductByNameTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Active");

            productManager.InsertProduct(book);

            Assert.AreEqual(productManager.GetProductsByName("book").Count,1);
        }
        [TestMethod]
        public void GetProductByIdTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Active");

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Active");

            productManager.InsertProduct(book);
            productManager.InsertProduct(audioBook);

            Assert.AreEqual(productManager.GetProductById(1).GetTitle(), "Book");

        }
        [TestMethod]
        public void GetProductByGenreTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3, "Active");

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Active");

            productManager.InsertProduct(book);
            productManager.InsertProduct(audioBook);

            Assert.AreEqual(productManager.GetProductsByGenre("Horror").Count, 1);

        }
        [TestMethod]
        public void InsertInactiveProductTest()
        {
            ProductMockManager productMockManager = new ProductMockManager();
            ProductManager productManager = new ProductManager(productMockManager);

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3, "Inactive");

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), 2, "Audio book", "Krasen", "a", "In_stock", 1000, "Mystery", 3, "Inactive");

            productMockManager.InsertInactiveProduct(book);
            productMockManager.InsertInactiveProduct(audioBook);

            Assert.IsTrue(productManager.GetAllInactiveProducts().Contains(book));
            Assert.IsTrue(productManager.GetAllInactiveProducts().Contains(audioBook));
            Assert.AreEqual(productManager.GetAllInactiveProducts().Count,2);


        }
        [TestMethod]
        public void GetAllInactiveProductsTest()
        {
            ProductMockManager productMockManager = new ProductMockManager();
            ProductManager productManager = new ProductManager(productMockManager);

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3, "Inactive");

            productMockManager.InsertInactiveProduct(book);

            Assert.IsTrue(productManager.GetAllInactiveProducts().Contains(book));
            Assert.AreEqual(productManager.GetAllInactiveProducts().Count, 1);


        }
        [TestMethod]
        public void GetInactiveProductsByNameTest()
        {
            ProductMockManager productMockManager = new ProductMockManager();
            ProductManager productManager = new ProductManager(productMockManager);

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3, "Inactive");

            productMockManager.InsertInactiveProduct(book);

            Assert.IsTrue(productManager.GetInactiveProductsByName("Book").Contains(book));
            Assert.AreEqual(productManager.GetInactiveProductsByName("Book").Count, 1);
        }
        [TestMethod]
        public void GetAllInactiveBooksTest()
        {
            ProductMockManager productMockManager = new ProductMockManager();
            ProductManager productManager = new ProductManager(productMockManager);

            Book book = new Book(100, "Papercover", 1, "Book", "Krasen", "a", "In_stock", 1000, "Horror", 3, "Inactive");

            productMockManager.InsertInactiveProduct(book);

            Assert.IsTrue(productManager.GetAllInactiveBooks().Contains(book));
            Assert.AreEqual(productManager.GetAllInactiveProducts().Count, 1);


        }
    }
}
