using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Strategy_design_pattern
{
    public class BiographyGenreFilter : IFilterByGenreStrategy
    {
        private ProductManager productManager;
        public BiographyGenreFilter(ProductManager productManager)
        {
            this.productManager = productManager;
        }
        public List<Product> GetFilteredProducts(string genre)
        {
            return productManager.GetPRoductsByFilter("Biography");
        }
    }
}
