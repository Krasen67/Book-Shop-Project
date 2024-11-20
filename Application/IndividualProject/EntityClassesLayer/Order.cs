using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class Order
    {
        private User user;
        private List<CartItem> cartItems;
        private string address;

        public Order(User user, List<CartItem>cartItems, string address)
        {
            this.user = user;
            this.cartItems = cartItems;
            this.address = address;
        }

        public User GetUser() { return user; }
        public List<CartItem> GetItemsInOrder() { return cartItems; }
        public string GetAddress() { return address; }


    }
}
