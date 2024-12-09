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
        void InsertToCart(User user, CartItem cartItem);
        List<CartItem> GetProductsByUserId(int userId);
        void AddQuantityToProduct(User user, CartItem cartItem);
        void DeleteProductFromCart(User user, Product product);
    }
}
