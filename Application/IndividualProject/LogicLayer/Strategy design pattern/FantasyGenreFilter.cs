using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Strategy_design_pattern
{
    public class FantasyGenreFilter : IFilterByGenreStrategy
    {
        private ProductManager productManager;

        public FantasyGenreFilter(ProductManager productManager)
        {
            this.productManager = productManager;
        }

        public List<Product> GetFilteredProducts(string genre)
        {
            return productManager.GetPRoductsByFilter("Fantasy");
        }
    }
}
