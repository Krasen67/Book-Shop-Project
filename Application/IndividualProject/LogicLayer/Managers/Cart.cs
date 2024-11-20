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

        public void InsertToCart(int userId, CartItem cartItem)
        {
            _cartDBManager.InsertToCart(userId, cartItem);
        }
        public List<CartItem> GetProductsByUserId(int userId)
        {
            return _cartDBManager.GetProductsByUserId(userId);
        }
        public void AddQuantityToProduct(int userId, CartItem cartItem)
        {
            _cartDBManager.AddQuantityToProduct(userId, cartItem);
        }
        public void DeleteProductFromCart(int userId, int productId)
        {
            _cartDBManager.DeleteProductFromCart(userId, productId);
        }

    }
}
