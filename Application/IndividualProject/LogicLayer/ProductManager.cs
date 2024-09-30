using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;

namespace LogicLayer
{
    public class ProductManager
    {
        IProductDBManager _dbManager;
        public ProductManager(IProductDBManager productManager) 
        {
            _dbManager = productManager;
        }

        public int InsertProduct(Product product)
        {
           return _dbManager.InsertProduct(product);
        }
        public List<Product> GetAllProducts()
        {
            return _dbManager.GetAllProducts();
        }
        public List<Product> GetProductsByName(string title)
        {
            string title1 = title.ToLower();

            return _dbManager.GetProductsByName(title1);
        }

    }
}
