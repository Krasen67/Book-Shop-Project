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
        private string filter;

        public TypeFilter(string filter)
        {
            this.filter = filter;
        }
        public List<Product> GetFilteredProducts(List<Product> products)
        {
            List<Product> filteredProducts = new List<Product>();
            foreach (Product p in products)
            {
                if (filter == "Book")
                {
                    if (p is Book)
                    {
                        filteredProducts.Add(p);
                    }
                }
                else if (filter == "Audiobook")
                {
                    if (p is AudioBook)
                    {
                        filteredProducts.Add(p);
                    }
                }
            }
            return filteredProducts;
        }
    }
}
