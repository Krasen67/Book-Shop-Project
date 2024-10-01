using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class BookManager
    {
        IBookDBManager _dbManager;
        public BookManager(IBookDBManager bookDBManager)
        {
            _dbManager = bookDBManager;
        }
        public void InsertBook(int bookID, Book book)
        {
            _dbManager.InsertBook(bookID, book);
        }
        public void EditBook(Book book)
        {
            _dbManager.EditBook(book);
        }
        public void DeleteBook(int bookID)
        {
            _dbManager.DeleteBook(bookID);
        }
        public List<Book> GetAllBooks(string type)
        {
            if (type == "Book")
            {
                return _dbManager.GetAllBooks();
            }
            return null;
        }
    

    }
}
