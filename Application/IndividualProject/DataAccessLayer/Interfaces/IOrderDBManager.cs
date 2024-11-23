using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IOrderDBManager
    {
        public void InsertOrder(Order order);
        public List<Order> GetOrdersByUserId(User user);
        public int GetTotalOrderedBooks();
        public int GetTotalOrderedAudiobooks();
    }
}
