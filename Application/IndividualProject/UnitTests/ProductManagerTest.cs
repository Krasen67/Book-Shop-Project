using EntityClassesLayer;
using EntityClassesLayer.Enums;
using EntityClassesLayer.Exceptions;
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

            int productId = 1;

            Book product = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(product);

            Assert.AreEqual(productManager.GetProductById(1).GetId(), 1);    
        }
        [TestMethod]
        public void InsertProductButLeaveTitleEmptyTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book product = new Book(100, CoverType.Papercover.ToString(), productId, "", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(product);

            Assert.ThrowsException<InvalidPropertiesException>(() => product.CheckProperties(product.GetTitle(), product.GetAuthor(), product.GetDescription(), product.GetAvailiabilityAsString(), product.GetPrice(), product.GetGenre().ToString(), product.GetQuantity())); 
        }
        [TestMethod]
        public void InsertProductButLeaveAuthorEmptyTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book product = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(product);

            Assert.ThrowsException<InvalidPropertiesException>(() => product.CheckProperties(product.GetTitle(), product.GetAuthor(), product.GetDescription(), product.GetAvailiabilityAsString(), product.GetPrice(), product.GetGenre().ToString(), product.GetQuantity()));
        }
        [TestMethod]
        public void InsertProductButLeaveDescriptionEmptyTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book product = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(product);

            Assert.ThrowsException<InvalidPropertiesException>(() => product.CheckProperties(product.GetTitle(), product.GetAuthor(), product.GetDescription(), product.GetAvailiabilityAsString(), product.GetPrice(), product.GetGenre().ToString(), product.GetQuantity()));
        }
        [TestMethod]
        public void GetAllProductsTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(book);

            Assert.AreEqual(productManager.GetAllActiveProducts().Count, 1);
        }
        [TestMethod]
        public void EditProductTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            Book editedBook = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Horror.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(book);
            productManager.EditProduct(editedBook);

            Assert.AreEqual<string>(productManager.GetProductById(1).GetGenre().ToString(), "Horror");
        }
        [TestMethod]
        public void EditProductQuantityTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            Book editedBook = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Horror.ToString(), 6, Status.Active.ToString());

            productManager.InsertProduct(book);
            productManager.EditProductQuantity(editedBook);

            Assert.AreEqual<int>(productManager.GetProductById(1).GetQuantity(), 6);

        }
        [TestMethod]
        public void DeleteProductTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(book);

            productManager.DeleteProduct(book);

            Assert.AreEqual(productManager.GetAllActiveProducts().Count, 0);

        }
        [TestMethod]
        public void GetProductByNameTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());
            productManager.InsertProduct(book);

            Assert.AreEqual(productManager.GetProductsByName("book").Count,1);
        }
        [TestMethod]
        public void GetProductByIdTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            int product2Id = 2;

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), product2Id, "Audio book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(book);
            productManager.InsertProduct(audioBook);

            Assert.AreEqual(productManager.GetProductById(1).GetTitle(), "Book");

        }
        [TestMethod]
        public void GetProductByGenreTest()
        {
            ProductManager productManager = new ProductManager(new ProductMockManager());

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Horror.ToString(), 3, Status.Active.ToString());

            int product2Id=2;

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), product2Id, "Audio book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Active.ToString());

            productManager.InsertProduct(book);
            productManager.InsertProduct(audioBook);

            Assert.AreEqual(productManager.GetProductsByGenre("Horror").Count, 1);

        }
        [TestMethod]
        public void InsertInactiveProductTest()
        {
            ProductMockManager productMockManager = new ProductMockManager();
            ProductManager productManager = new ProductManager(productMockManager);

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Horror.ToString(), 3, Status.Inactive.ToString());

            int product2Id = 2;

            AudioBook audioBook = new AudioBook("Krasen", new TimeSpan(1, 27, 20), product2Id, "Audio book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Mystery.ToString(), 3, Status.Inactive.ToString());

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

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Horror.ToString(), 3, Status.Inactive.ToString());

            productMockManager.InsertInactiveProduct(book);

            Assert.IsTrue(productManager.GetAllInactiveProducts().Contains(book));
            Assert.AreEqual(productManager.GetAllInactiveProducts().Count, 1);


        }
        [TestMethod]
        public void GetInactiveProductsByNameTest()
        {
            ProductMockManager productMockManager = new ProductMockManager();
            ProductManager productManager = new ProductManager(productMockManager);

            int productId = 1;

            Book book = new Book(100, CoverType.Papercover.ToString(), productId, "Book", "Krasen", "a", Availability.In_stock.ToString(), 1000, Genres.Horror.ToString(), 3, Status.Inactive.ToString());

            productMockManager.InsertInactiveProduct(book);

            Assert.IsTrue(productManager.GetInactiveProductsByName("Book").Contains(book));
            Assert.AreEqual(productManager.GetInactiveProductsByName("Book").Count, 1);
        }
    }
}
