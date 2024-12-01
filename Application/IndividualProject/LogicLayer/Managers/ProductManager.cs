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
        public List<Product> GetAllProducts()
        {
            return _dbManager.GetAllProducts();
        }
        public void EditProduct(Product product)
        {
            _dbManager.EditProduct(product);
        }
        public void DeleteProduct(Product product)
        {
            _dbManager.DeleteProduct(product);
        }
        public List<Product> GetProductsByName(string searchText)
        {
            return _dbManager.GetProductByName(searchText);
        }
        public List<Product> GetPRoductsByFilter(string filter)
        {
            if (filter == "Book")
            {
                return _dbManager.GetAllBooks();
            }
            else if (filter == "Audio book")
            {
                return _dbManager.GetAllAudioBooks();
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
        public Dictionary<string, int> GetBooksChartData()
        {
            var topBooks = _dbManager.GetTop5PopularBooksAndSoldCount();
            Dictionary<string, int> chartData = new Dictionary<string, int>();

            foreach (var book in topBooks)
            {
                chartData[book.Key.GetTitle()] = book.Value;
            }

            return chartData;
        }
        public Dictionary<string, int> GetAudiobooksChartData()
        {
            var topAudiobooks = _dbManager.GetTop5PopularAudioBooksAndSoldCount();
            Dictionary<string, int> chartData = new Dictionary<string, int>();

            foreach (var audiobook in topAudiobooks)
            {
                chartData[audiobook.Key.GetTitle()] = audiobook.Value;
            }

            return chartData;
        }
        public List<Product> GetProductsWithPagination(int pageNumber, int pageSize)
        {
            return _dbManager.GetProductsWithPagination(pageNumber, pageSize);
        }



    }
}
