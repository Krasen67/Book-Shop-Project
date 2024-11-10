using DataAccessLayer;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class Recommendation_algorithm
    {
        UserManager userManager = new UserManager(new UserDBManager());
        OrderManager orderManager = new OrderManager(new OrderDBManager());
        ProductManager productManager = new ProductManager(new ProductDBManager());


        private List<Product> allProducts=new List<Product>();
        private List<User> allUsers = new List<User>();
        private List<Order> allOrders = new List<Order>();


        private List<Product> recommendedBooks=new List<Product>();

        private List<Order> currentUserOrders = new List<Order>();




        public void FillRecomendedBooks(int userId)
        {
            User currentUser=userManager.GetUserById(userId);
            
                foreach(User user in allUsers)
                {
                    if(user.getId() != userId)
                    {
                       allOrders= GetOrdersByUserId(user.getId());
                    }
                }
                currentUserOrders=CurrentUserOrders(userId);
            



        }
        private List<Order> GetOrdersByUserId(int userId)
        {
            foreach (User user in allUsers)
            {
               return orderManager.GetOrdersByUserId(user.getId());
            }

            return null;
        }
        private List<Order> CurrentUserOrders(int userId)
        {
            return orderManager.GetOrdersByUserId(userId);
        }
        private void RemoveRepeatingProducts(int userId)
        {
            currentUserOrders=CurrentUserOrders(userId);
            List<OrderedProducts> currentUserOrderedProduct;
            List<OrderedProducts> allUsersOrderedProduct;

            foreach (Order order in allOrders)
            {
                foreach(Order order1 in currentUserOrders)
                {
                    currentUserOrderedProduct = order.GetOrderedProducts();
                    allUsersOrderedProduct=order1.GetOrderedProducts();

                    foreach(OrderedProducts product in currentUserOrderedProduct)
                    {
                        foreach(OrderedProducts product2 in allUsersOrderedProduct)
                        {
                            if (product.GetProduct().GetId() == product2.GetProduct().GetId())
                            {
                               allUsersOrderedProduct.Remove(product);
                            }
                        }
                    }
                }
            }

        }
        private void GetAllUsers()
        {
            allUsers = userManager.GetAllUsers();
        }
        private void GetAllPRoducts()
        {
            allProducts = productManager.GetAllProducts();
        }
    }
}
