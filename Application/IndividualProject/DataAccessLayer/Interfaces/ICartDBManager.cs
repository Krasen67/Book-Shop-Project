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
        public void InsertToCart(User user, CartItem cartItem);
        public List<CartItem> GetProductsByUserId(int userId);
        public void AddQuantityToProduct(User user, CartItem cartItem);
        public void DeleteProductFromCart(User user, Product product);
    }
}
