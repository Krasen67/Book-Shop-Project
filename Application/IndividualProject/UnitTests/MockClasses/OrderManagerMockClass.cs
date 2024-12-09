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
            int audiobookCount = 0;
            foreach (Order order in orders)
            {
                foreach (CartItem cartItem in order.GetItemsInOrder())
                {
                    if(cartItem.GetProduct() is AudioBook)
                    {
                        audiobookCount++;
                    }
                }
            }
            return audiobookCount;
        }

        public int GetTotalOrderedBooks()
        {
            int bookCount = 0;
            foreach (Order order in orders)
            {
                foreach (CartItem cartItem in order.GetItemsInOrder())
                {
                    if (cartItem.GetProduct() is Book)
                    {
                        bookCount++;
                    }
                }
            }
            return bookCount;
        }

        public void InsertOrder(Order order)
        {
            orders.Add(order);
        }
    }
}
