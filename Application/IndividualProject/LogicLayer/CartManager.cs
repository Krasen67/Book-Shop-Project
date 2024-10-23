using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class CartManager
    {
        ICartDBManager _cartDBManager;

        public CartManager(ICartDBManager cartDBManager)
        {
            _cartDBManager = cartDBManager;
        }

        public void InsertToCart(int userId, int productId, int quantity)
        {
            _cartDBManager.InsertToCart(userId, productId, quantity);
        }
        public List<int> GetProductsByUserId(int userId)
        {
            return _cartDBManager.GetProductsByUserId(userId);
        }
        public void RemoveProductFromCart(int userId, int productId)
        {
            _cartDBManager.RemoveProductFromCart(userId, productId);
        }
        public int GetProductQuantityById(int userId, int productId)
        {
            return _cartDBManager.GetProductQuantityById(userId, productId);
        }
        public void AddQuantityToProduct(int userId, int productId, int quantityToAdd)
        {
            _cartDBManager.AddQuantityToProduct(userId, productId, quantityToAdd);
        }
        public void DeleteProductFromCart(int userId, int productId)
        {
            _cartDBManager.DeleteProductFromCart(userId, productId);
        }

    }
}
