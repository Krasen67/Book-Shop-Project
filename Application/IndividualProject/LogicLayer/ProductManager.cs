using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;

namespace LogicLayer
{
    public class ProductManager
    {
        IProductDBManager _dbManager;
        IBookDBManager _bookDBManager;
        IAudioBookDBManager _audioBookDBManager;
        public ProductManager(IProductDBManager productManager,IBookDBManager bookDBManager,IAudioBookDBManager audioBookDBManager) 
        {
            _dbManager = productManager;
            _bookDBManager = bookDBManager;
            _audioBookDBManager = audioBookDBManager;
        }

        //Product methods
        public int InsertProduct(Product product)
        {
           return _dbManager.InsertProduct(product);
        }
        public List<Product> GetAllProducts()
        {
            return _dbManager.GetAllProducts();
        }
        public List<Product> GetProductsByName(string title)
        {
            string title1 = title.ToLower();

            return _dbManager.GetProductsByName(title1);
        }
        public List<Product> GetProductsByFilter(string filter)
        {
            if (filter == "Book")
            {
                return _bookDBManager.GetAllBooks().Cast<Product>().ToList();
            }
            else if (filter == "Audio book")
            {
                return _audioBookDBManager.GetAllAudioBooks().Cast<Product>().ToList();
            }
            return null;
        }
        //Book methods
        public void InsertBook(int bookID, Book book)
        {
            _bookDBManager.InsertBook(bookID, book);
        }
        public void EditBook(Book book)
        {
            _bookDBManager.EditBook(book);
        }
        public void DeleteBook(int bookID)
        {
            _bookDBManager.DeleteBook(bookID);
        }
        public List<Book> GetAllBooks(string type)
        {
            if (type == "Book")
            {
                return _bookDBManager.GetAllBooks();
            }
            return null;
        }
        //Audio book methods
        public void InsertAudioBook(int audioBookID, AudioBook audioBook)
        {
            _audioBookDBManager.InsertAudioBook(audioBookID, audioBook);
        }
        public void EditAudioBook(AudioBook audioBook)
        {
            _audioBookDBManager.EditAudioBook(audioBook);
        }
        public void DeleteAudioBook(int audioBookID)
        {
            _audioBookDBManager.DeleteAudioBook(audioBookID);
        }
        public List<AudioBook> GetAllFilter(string type)
        {
            if (type == "Audio book")
            {
                return _audioBookDBManager.GetAllAudioBooks();
            }
            return null;
        }


    }
}
