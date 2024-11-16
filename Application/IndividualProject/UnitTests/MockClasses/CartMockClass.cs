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
        private List<OrderedProducts> Orderedproducts= new List<OrderedProducts>();

        public void InsertToCart(int userId, OrderedProducts orderedProducts)
        {
            Orderedproducts.Add(orderedProducts);

            Order order = new Order(userId, Orderedproducts,null);

            orders.Add(order);          
        }
        public List<OrderedProducts> GetProductsByUserId(int userId)
        {
            List<OrderedProducts > products = new List<OrderedProducts>();  
            foreach (Order order in orders)
            {
                if(order.GetUserId() == userId)
                {
                    foreach(OrderedProducts orderedProducts in order.GetOrderedProducts())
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
                if(order.GetUserId() == userId)
                {
                    foreach(OrderedProducts orderProducts in order.GetOrderedProducts())
                    {
                        if(orderProducts.GetProduct().GetId() == productId)
                        {
                            order.GetOrderedProducts().Remove(orderProducts);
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
        public void AddQuantityToProduct(int userId, OrderedProducts orderedProducts)
        {
            int quantity = 0;
            foreach (Order order in orders)
            {
                if (order.GetUserId() == userId)
                {
                    foreach (OrderedProducts orderProducts1 in order.GetOrderedProducts())
                    {
                        if (orderProducts1.GetProduct().GetId() == orderedProducts.GetProduct().GetId())
                        {
                            quantity = orderProducts1.GetQuantity();
                            quantity = quantity + orderedProducts.GetQuantity();
                            OrderedProducts newOrderedProductWithNewQuantity = new OrderedProducts(orderedProducts.GetProduct(),quantity);

                            List<OrderedProducts> orderedProductsWithNewQuantity= order.GetOrderedProducts();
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
