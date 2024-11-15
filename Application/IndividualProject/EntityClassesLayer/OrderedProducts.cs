using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class OrderedProducts
    {
        private Product product;
        private int quantity;


        public OrderedProducts(Product product, int quantity)
        {
            this.product = product;
            this.quantity = quantity;
        }

        public Product GetProduct() {  return this.product; }
        public int GetQuantity() { return this.quantity; }
        public override int GetHashCode()
        {
            if (product.GetId().HasValue)
                return product.GetId().Value;
            return -1;
        }
    }
}
