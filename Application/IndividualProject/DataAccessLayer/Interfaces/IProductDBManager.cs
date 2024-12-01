using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IProductDBManager
    {
        public int InsertProduct(Product product);
        public List<Product> GetAllProducts();
        public void EditProduct(Product product);
        public void DeleteProduct(Product product);
        public List<Product> GetProductByName(string name);
        public List<Product> GetAllBooks();
        public List<Product> GetAllAudioBooks();
        public Product GetProductById(int productId);
        public List<Product> GetProductsByGenre(string genre);
        public List<Product> GetTop5PopularBooks();
        public List<Product> GetTop5PopularAudioBooks();
        public Dictionary<Product, int> GetTop5PopularBooksAndSoldCount();
        public Dictionary<Product, int> GetTop5PopularAudioBooksAndSoldCount();
        public List<Product> GetProductsWithPagination(int pageNumber, int pageSize);

    }
}
