using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class Order
    {
        private int id;
        private User user;
        private List<CartItem> cartItems;
        private string address;
        private DateTime dateOfOrder;

        public Order(int id,User user, List<CartItem>cartItems, string address,DateTime dateTime)
        {
            this.id = id;
            this.user = user;
            this.cartItems = cartItems;
            this.address = address;
            this.dateOfOrder = dateTime;
        }
        public Order(User user, List<CartItem> cartItems, string address, DateTime dateTime)
        {
            this.user = user;
            this.cartItems = cartItems;
            this.address = address;
            this.dateOfOrder = dateTime;
        }



        public int getId() { return id; }
        public User GetUser() { return user; }
        public List<CartItem> GetItemsInOrder() { return cartItems; }
        public string GetAddress() { return address; }
        public DateTime GetDateOfOrder() { return dateOfOrder; }
        public string GetDateOfOrderFormatted()
        {
            return dateOfOrder.ToString("dd MMMM yyyy");
        }

    }
}
