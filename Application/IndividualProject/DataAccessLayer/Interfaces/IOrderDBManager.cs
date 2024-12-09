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
        void InsertOrder(Order order);
        List<Order> GetOrdersByUserId(User user);
        int GetTotalOrderedBooks();
        int GetTotalOrderedAudiobooks();
    }
}
