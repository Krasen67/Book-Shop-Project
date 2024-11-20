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
        public void InsertToCart(int userId, CartItem cartItem);
        public List<CartItem> GetProductsByUserId(int userId);
        public int GetProductQuantityById(int userId, int productId);
        public void AddQuantityToProduct(int userId, CartItem cartItem);
        public void DeleteProductFromCart(int userId, int productId);
    }
}
