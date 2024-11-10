using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface ICartDBManager
    {
        public void InsertToCart(int userId, OrderedProducts orderedProducts);
        public List<OrderedProducts> GetProductsByUserId(int userId);
        public void RemoveProductFromCart(int userId, int productId);
        public int GetProductQuantityById(int userId, int productId);
        public void AddQuantityToProduct(int userId, OrderedProducts orderedProducts);
        public void DeleteProductFromCart(int userId, int productId);
    }
}
