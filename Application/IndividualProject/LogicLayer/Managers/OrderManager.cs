using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Managers
{
    public class OrderManager
    {
        private IOrderDBManager _orderDBManager;

        public OrderManager(IOrderDBManager orderDBManager)
        {
            _orderDBManager = orderDBManager;
        }
        public void InsertOrder(Order order)
        {
            _orderDBManager.InsertOrder(order);
        }
        public List<Order> GetOrdersByUserId(User user)
        {
            return _orderDBManager.GetOrdersByUserId(user);
        }
        public int GetTotalOrderedBooks()
        {
            return _orderDBManager.GetTotalOrderedBooks();
        }
        public int GetTotalOrderedAudiobooks()
        {
            return _orderDBManager.GetTotalOrderedAudiobooks();
        }
    }
}
