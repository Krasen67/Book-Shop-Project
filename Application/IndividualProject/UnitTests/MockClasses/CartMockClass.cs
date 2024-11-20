using DataAccessLayer;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.MockClasses
{
    public class CartMockClass : ICartDBManager
    {
        
        private List<Order> orders = new List<Order>();
        private List<CartItem> Orderedproducts= new List<CartItem>();

        public void InsertToCart(int userId, CartItem orderedProducts)
        {
            Orderedproducts.Add(orderedProducts);

            Order order = new Order(userId, Orderedproducts,null);

            orders.Add(order);          
        }
        public List<CartItem> GetProductsByUserId(int userId)
        {
            List<CartItem > products = new List<CartItem>();  
            foreach (Order order in orders)
            {
                if(order.GetUser().getId() == userId)
                {
                    foreach(CartItem orderedProducts in order.GetItemsInOrder())
                    {
                        products.Add(orderedProducts);
                    }
                }
            }
            return products;
        }
        public void DeleteProductFromCart(int userId, int productId)
        {
            foreach (Order order in orders)
            {
                if(order.GetUser().getId() == userId)
                {
                    foreach(CartItem orderProducts in order.GetItemsInOrder())
                    {
                        if(orderProducts.GetProduct().GetId() == productId)
                        {
                            order.GetItemsInOrder().Remove(orderProducts);
                            break;
                        }
                    }
                }
            }
        }
        public int GetProductQuantityById(int userId, int productId)
        {
            throw new NotImplementedException();
        }
        public void AddQuantityToProduct(int userId, CartItem orderedProducts)
        {
            int quantity = 0;
            foreach (Order order in orders)
            {
                if (order.GetUser().getId() == userId)
                {
                    foreach (CartItem orderProducts1 in order.GetItemsInOrder())
                    {
                        if (orderProducts1.GetProduct().GetId() == orderedProducts.GetProduct().GetId())
                        {
                            quantity = orderProducts1.GetQuantity();
                            quantity = quantity + orderedProducts.GetQuantity();
                            CartItem newOrderedProductWithNewQuantity = new CartItem(orderedProducts.GetProduct(),quantity);

                            List<CartItem> orderedProductsWithNewQuantity= order.GetItemsInOrder();
                            orderedProductsWithNewQuantity.Remove(orderProducts1);
                            orderedProductsWithNewQuantity.Add(newOrderedProductWithNewQuantity);
                            break;
                        }
                    }
                }
            }
        }
    }
}
