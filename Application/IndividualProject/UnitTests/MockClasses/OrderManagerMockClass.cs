using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.MockClasses
{
    public class OrderManagerMockClass : IOrderDBManager
    {
        private List<Order> orders=new List<Order>();   

        public List<Order> GetOrdersByUserId(User user)
        {
            List<Order> ordersResult = new List<Order>();
            foreach (Order order in orders)
            {
                if (order.GetUser().getId() == user.getId())
                {
                    ordersResult.Add(order);
                }
            }
            return ordersResult;
        }

        public int GetTotalOrderedAudiobooks()
        {
            throw new NotImplementedException();
        }

        public int GetTotalOrderedBooks()
        {
            throw new NotImplementedException();
        }

        public void InsertOrder(Order order)
        {
            orders.Add(order);
        }
    }
}
