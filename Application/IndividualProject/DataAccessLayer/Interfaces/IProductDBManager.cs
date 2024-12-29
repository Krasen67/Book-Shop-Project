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
        List<Product> GetAllActiveProducts();
        List<Product> GetAllInactiveProducts();

        void EditProduct(Product product);
        void DeleteProduct(Product product);
        List<Product> GetProductByName(string name);
        List<Product> GetAllBooks();
        List<Product> GetAllAudioBooks();
        Product GetProductById(int productId);
        List<Product> GetProductsByGenre(string genre);
        List<Product> GetTop5PopularBooks();
        List<Product> GetTop5PopularAudioBooks();
        List<Product> GetProductsWithPagination(int pageNumber, int pageSize);

    }
}
