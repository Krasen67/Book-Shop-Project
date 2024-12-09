using EntityClassesLayer;
using LogicLayer.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Strategy_design_pattern
{
    public class GenreFilter : IFilterStrategy
    {
        private string filter;

        public GenreFilter(string filter)
        {
            this.filter = filter;
        }
        public List<Product> GetFilteredProducts(List<Product> products)
        {
            List<Product> filteredProducts = new List<Product>();
            foreach (Product p in products)
            {
                if (p.GetGenres().ToString() == filter)
                {
                    filteredProducts.Add(p);
                }
            }
            return filteredProducts;
        }
    }
}
