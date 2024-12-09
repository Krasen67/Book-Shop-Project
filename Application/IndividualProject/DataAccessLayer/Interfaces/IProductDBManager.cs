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
        int InsertProduct(Product product);
        List<Product> GetAllProducts();
        void EditProduct(Product product);
        void DeleteProduct(Product product);
        List<Product> GetProductByName(string name);
        List<Product> GetAllBooks();
        List<Product> GetAllAudioBooks();
        Product GetProductById(int productId);
        List<Product> GetProductsByGenre(string genre);
        List<Product> GetTop5PopularBooks();
        List<Product> GetTop5PopularAudioBooks();
        Dictionary<Product, int> GetTop5PopularBooksAndSoldCount();
        Dictionary<Product, int> GetTop5PopularAudioBooksAndSoldCount();
        List<Product> GetProductsWithPagination(int pageNumber, int pageSize);

    }
}
