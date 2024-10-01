using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IBookDBManager
    {
        public void InsertBook(int bookID, Book book);
        public void EditBook(Book book);
        public void DeleteBook(int bookID);
        public List<Book> GetAllBooks();
    }
}
