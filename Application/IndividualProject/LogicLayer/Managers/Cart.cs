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

        public void InsertToCart(int userId, OrderedProducts orderedProducts)
        {
            _cartDBManager.InsertToCart(userId, orderedProducts);
        }
        public List<OrderedProducts> GetProductsByUserId(int userId)
        {
            return _cartDBManager.GetProductsByUserId(userId);
        }
        public void AddQuantityToProduct(int userId, OrderedProducts orderedProducts)
        {
            _cartDBManager.AddQuantityToProduct(userId, orderedProducts);
        }
        public void DeleteProductFromCart(int userId, int productId)
        {
            _cartDBManager.DeleteProductFromCart(userId, productId);
        }

    }
}
