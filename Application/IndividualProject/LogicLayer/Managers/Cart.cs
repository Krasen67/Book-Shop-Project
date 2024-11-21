using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Managers
{
    public class Cart
    {
        ICartDBManager _cartDBManager;

        public Cart(ICartDBManager cartDBManager)
        {
            _cartDBManager = cartDBManager;
        }

        public void InsertToCart(User user, CartItem cartItem)
        {
            _cartDBManager.InsertToCart(user, cartItem);
        }
        public List<CartItem> GetProductsByUserId(int userId)
        {
            return _cartDBManager.GetProductsByUserId(userId);
        }
        public void AddQuantityToProduct(User user, CartItem cartItem)
        {
            _cartDBManager.AddQuantityToProduct(user, cartItem);
        }
        public void DeleteProductFromCart(User user, Product product)
        {
            _cartDBManager.DeleteProductFromCart(user, product);
        }

    }
}
