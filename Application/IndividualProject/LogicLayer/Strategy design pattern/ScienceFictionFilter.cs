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
    public class ScienceFictionFilter : IFilterByGenreStrategy
    {
        ProductManager productManager = new ProductManager(new ProductDBManager());
        public List<Product> GetFilteredProducts(string genre)
        {
            return productManager.GetPRoductsByFilter("Science_Fiction");
        }
    }
}
