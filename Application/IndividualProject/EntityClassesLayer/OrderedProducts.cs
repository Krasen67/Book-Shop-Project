using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class OrderedProducts
    {
        private int order_id;
        private Product product;
        private int quantity;

        public OrderedProducts(int order_id,Product product, int quantity)
        {
            this.order_id = order_id;
            this.product = product;
            this.quantity = quantity;
        }

        public OrderedProducts(Product product, int quantity)
        {
            this.product = product;
            this.quantity = quantity;
        }

        public Product GetProduct() {  return this.product; }
        public int GetQuantity() { return this.quantity; }
        public int GetOrder_id() { return this.order_id; }
        
    }
}
