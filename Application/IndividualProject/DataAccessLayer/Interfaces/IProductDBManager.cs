using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IProductDBManager
    {
        public int InsertProduct(Product product);
        public List<Product> GetAllProducts();
        public List<Product> GetProductsByName(string name);
    }
}
