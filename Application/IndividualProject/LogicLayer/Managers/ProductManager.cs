using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Managers
{
    public class ProductManager
    {
        private IProductDBManager _dbManager;

        public ProductManager(IProductDBManager dbManager)
        {
            _dbManager = dbManager;
        }
        public int InsertProduct(Product product)
        {
            return _dbManager.InsertProduct(product);
        }
        public List<Product> GetAllActiveProducts()
        {
            return _dbManager.GetAllActiveProducts();
        }
        public List<Product> GetAllInactiveProducts()
        {
            return _dbManager.GetAllInactiveProducts();
        }
        public void EditProduct(Product product)
        {
            _dbManager.EditProduct(product);
        }
        public void EditProductQuantity(Product product)
        {
            _dbManager.EditProductQuantity(product);
        }
        public void DeleteProduct(Product product)
        {
            _dbManager.DeleteProduct(product);
        }
        public List<Product> GetProductsByName(string searchText)
        {
            return _dbManager.GetProductByName(searchText);
        }
        public List<Product> GetInactiveProductsByName(string name)
        {
            return _dbManager.GetInactiveProductsByName(name);
        }
        public List<Product> GetProductsByFilter(string filter)
        {
            if (filter == "Book")
            {
                return _dbManager.GetAllBooks();
            }
            else if (filter == "Audiobook")
            {
                return _dbManager.GetAllAudioBooks();
            }
            return null;
        }
        public List<Product> GetInactiveProductsByFilter(string filter)
        {
            if (filter == "Book")
            {
                return _dbManager.GetAllInactiveBooks();
            }
            else if (filter == "Audiobook")
            {
                return _dbManager.GetAllInactiveAudioBooks();
            }
            return null;
        }
        public Product GetProductById(int id)
        {
            return _dbManager.GetProductById(id);
        }
        public List<Product> GetProductsByGenre(string genre)
        {
            return _dbManager.GetProductsByGenre(genre);
        }
        public List<Product> GetTop5PopularBooks()
        {
            return _dbManager.GetTop5PopularBooks();
        }
        public List<Product> GetTop5PopularAudioBooks()
        {
            return _dbManager.GetTop5PopularAudioBooks();
        }
        public List<Product> GetProductsWithPagination(int pageNumber, int pageSize)
        {
            return _dbManager.GetProductsWithPagination(pageNumber, pageSize);
        }
    }
}
