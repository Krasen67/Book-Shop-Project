using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public interface IFilterStrategy
    {
        List<Product> GetFilteredProducts(List<Product> products);
    }
}
