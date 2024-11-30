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
        private List<CartItem> cartProducts= new List<CartItem>();

        public void InsertToCart(User user, CartItem orderedProducts)
        {
            cartProducts.Add(orderedProducts);

            Order order = new Order(user, cartProducts,null,DateTime.Now);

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
        public int GetProductQuantityById(int userId, int productId)
        {
            throw new NotImplementedException();
        }

        public void AddQuantityToProduct(User user, CartItem cartItem)
        {
            int quantity = 0;
            foreach (Order order in orders)
            {
                if (order.GetUser().getId() == user.getId())
                {
                    foreach (CartItem cartItem1 in order.GetItemsInOrder())
                    {
                        if (cartItem1.GetProduct().GetId() == cartItem.GetProduct().GetId())
                        {
                            quantity = cartItem1.GetQuantity();
                            quantity = quantity + cartItem.GetQuantity();
                            CartItem newOrderedProductWithNewQuantity = new CartItem(cartItem.GetProduct(), quantity);

                            List<CartItem> orderedProductsWithNewQuantity = order.GetItemsInOrder();
                            orderedProductsWithNewQuantity.Remove(cartItem1);
                            orderedProductsWithNewQuantity.Add(newOrderedProductWithNewQuantity);
                            break;
                        }
                    }
                }
            }
        }
        public void DeleteProductFromCart(User user, Product product)
        {
            foreach (Order order in orders)
            {
                if (order.GetUser().getId() == user.getId())
                {
                    foreach (CartItem orderProducts in order.GetItemsInOrder())
                    {
                        if (orderProducts.GetProduct().GetId() == product.GetId())
                        {
                            order.GetItemsInOrder().Remove(orderProducts);
                            break;
                        }
                    }
                }
            }
        }
        public List<Order> GetOrders(int id)
        {
            List<Order> ordersById = new List<Order>();
            foreach (Order order in orders)
            {
                if (order.getId() == id)
                {
                    ordersById.Add(order);
                }
            }
            return ordersById;
        }
        public CartItem GetItemsInOrder(int id)
        {
            CartItem cartItem1=null;

            foreach(CartItem cartItem in cartProducts)
            {
                if(cartItem.GetProduct().GetId() == id)
                {
                    cartItem1 = cartItem;   
                }
            }

            return cartItem1;
        }
    }
}
