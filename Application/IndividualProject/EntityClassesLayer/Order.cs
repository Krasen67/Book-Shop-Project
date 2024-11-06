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
        private List<Product> products;
        private List<int> quantityOfProducts;
        private List<OrderedProducts> orderedProducts;
        private string address;

        public Order(int userId, List<Product> products,List<int> quantityOfProducts, string address)
        {
            this.userId = userId;
            this.products = products;
            this.quantityOfProducts = quantityOfProducts;
            this.address = address;
        }

        public int GetUserId() { return userId; }
        public List<Product> GetProducts() { return products; }
        public List <int> GetQuantityOfProducts() { return quantityOfProducts; }
        public string GetAddress() { return address; }

    }
}
