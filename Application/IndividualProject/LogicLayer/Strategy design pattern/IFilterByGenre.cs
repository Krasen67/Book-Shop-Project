using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Strategy_design_pattern
{
    public interface IFilterByGenre
    {
        public List<Product> GetFilteredProducts(string genre);
    }
}
