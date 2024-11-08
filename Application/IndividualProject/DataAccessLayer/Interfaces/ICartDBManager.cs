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
        public void InsertToCart(int userId, int productId, int quantity);
        public List<OrderedProducts> GetProductsByUserId(int userId);
        public void RemoveProductFromCart(int userId, int productId);
        public int GetProductQuantityById(int userId, int productId);
        public void AddQuantityToProduct(int userId, int productId, int quantityToAdd);
        public void DeleteProductFromCart(int userId, int productId);
    }
}
