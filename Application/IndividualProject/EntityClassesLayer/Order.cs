using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class Order
    {
        private int userId;
        private List<OrderedProducts> orderedProducts;
        private string address;

        public Order(int userId, List<OrderedProducts>orderedProducts, string address)
        {
            this.userId = userId;
            this.orderedProducts = orderedProducts;
            this.address = address;
        }

        public int GetUserId() { return userId; }
        public List<OrderedProducts> GetOrderedProducts() { return orderedProducts; }
        public string GetAddress() { return address; }
        //public void AddProduct(OrderedProducts product)
        //{
        //    orderedProducts.Add(product);
        //}

    }
}
