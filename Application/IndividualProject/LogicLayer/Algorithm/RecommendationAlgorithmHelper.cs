using EntityClassesLayer;
using LogicLayer.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Algorithm
{
    public class RecommendationAlgorithmHelper
    {
        private UserManager userManager;
        private OrderManager orderManager;

        public RecommendationAlgorithmHelper(UserManager userManager, OrderManager orderManager)
        {
            this.userManager = userManager;
            this.orderManager = orderManager;
        }
        public User GetCurrentUser(int userId)
        {
            return userManager.GetUserById(userId);
        }
        public List<User> GetAllOtherUsers(int userId)
        {
            List<User> allUsers = userManager.GetAllUsers();
            List<User> allUsersExceptCurrentOne = new List<User>();

            User currentUser = userManager.GetUserById(userId);

            foreach (User user in allUsers)
            {
                if (user.getId() != userId)
                {
                    allUsersExceptCurrentOne.Add(user);
                }
            }
            return allUsersExceptCurrentOne;
        }
        public List<Order> GetCurrentUserOrders(int userId)
        {
            User currentUser=userManager.GetUserById(userId);
            return orderManager.GetOrdersByUserId(currentUser);
        }
        public List<Order> GetAllOtherOrders(List<User> allOtherUsers)
        {
            List<Order> allOrders = new List<Order>();
            foreach (User user in allOtherUsers)
            {
                List<Order> userOrders = orderManager.GetOrdersByUserId(user);
                foreach (Order order in userOrders)
                {
                    allOrders.Add(order);
                }
            }

            return allOrders;
        }
        public HashSet<Product> CurrentUserOrderedProducts(int userId)
        {
            User currenUser = userManager.GetUserById(userId);
            List<Order> currentUserOrders = orderManager.GetOrdersByUserId(currenUser);
            HashSet<Product> currentUserOrderedProduct = new HashSet<Product>();


            foreach (Order order in currentUserOrders)
            {
                foreach (CartItem product in order.GetItemsInOrder())
                {
                    currentUserOrderedProduct.Add(product.GetProduct());
                }
            }

            return currentUserOrderedProduct;   
        }
        public HashSet<Product> OtherUsersOrderedProducts(int userId)
        {
            List<Order> otherUsersOrders = GetAllOtherOrders(GetAllOtherUsers(userId));
            HashSet<Product> otherUsersOrderedProducts = new HashSet<Product>();


            foreach (Order order in otherUsersOrders)
            {
                foreach (CartItem product in order.GetItemsInOrder())
                {
                    otherUsersOrderedProducts.Add(product.GetProduct());
                }
            }

            return otherUsersOrderedProducts;
        }
    }
}
