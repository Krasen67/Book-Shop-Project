using EntityClassesLayer;
using LogicLayer.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Strategy_design_pattern
{
    public class TypeFilter : IFilterStrategy
    {
        private ProductManager productManager;

        public TypeFilter(ProductManager productManager)
        {
            this.productManager = productManager;
        }
        public List<Product> GetFilteredProducts(string filter)
        {
            return productManager.GetPRoductsByFilter(filter);
        }
    }
}
