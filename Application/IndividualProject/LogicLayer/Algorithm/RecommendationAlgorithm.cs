using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;


namespace LogicLayer.Algorithm
{
    public class RecommendationAlgorithm
    {
        private ProductManager productManager;
        private UserManager userManager;
        private OrderManager orderManager;

        private List<Product> recommendedBooks = new List<Product>();

        public RecommendationAlgorithm(OrderManager orderManager,UserManager userManager,User user,ProductManager productManager)
        {
            this.productManager = productManager;
            this.userManager = userManager;
            this.orderManager = orderManager;


            if (GetCurrentUserOrders(user.getId()).Count == 0)
            {
                recommendedBooks = new List<Product>();
                return;
            }

            List<User> allOtherUsers = GetAllOtherUsers(user.getId());
            Product[] allOtherOrderedProducts = FilterOutPreviouslyPurchasedProducts(user.getId(), allOtherUsers);
            recommendedBooks = GetRecommendedProducts(allOtherUsers, allOtherOrderedProducts);
        }

        //User Managment
        private User GetCurrentUser(int userId)
        {
            return userManager.GetUserById(userId);
        }
        private List<User> GetAllOtherUsers(int userId)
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

        //Order Managment
        private List<Order> GetCurrentUserOrders(int userId)
        {
            User currentUser = userManager.GetUserById(userId);
            return orderManager.GetOrdersByUserId(currentUser);
        }
        private List<Order> GetAllOtherOrders(List<User> allOtherUsers)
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

        //Product Managment
        private HashSet<Product> CurrentUserOrderedProducts(int userId)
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
        private HashSet<Product> OtherUsersOrderedProducts(int userId)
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

        //Recommendation logic
        public List<Product> GetRecommendedBooks() { return recommendedBooks; }
        private Product[] FilterOutPreviouslyPurchasedProducts(int userId, List<User> allOtherUsers)
        {
            User currenUser = GetCurrentUser(userId);
            List<Order> currentUserOrders = GetCurrentUserOrders(userId);
            if (currentUserOrders.Count > 0)
            {
                HashSet<Product> currentUserOrderedProduct = CurrentUserOrderedProducts(userId);
                HashSet<Product> allOtherUsersOrderedProduct = OtherUsersOrderedProducts(userId);

                allOtherUsersOrderedProduct.ExceptWith(currentUserOrderedProduct);

                return allOtherUsersOrderedProduct.ToArray();
            }
            return null;
        }
        private List<Product> GetRecommendedProducts(List<User> users, Product[] allProducts)
        {
            Dictionary<Product, int> productCount = new Dictionary<Product, int>();
            List<Product> products = allProducts.ToList();
            if (products.Count > 0)
            {
                foreach (User user in users)
                {
                    foreach (Order order in GetCurrentUserOrders(user.getId()))
                    {
                        foreach (CartItem orderedProducts in order.GetItemsInOrder())
                        {
                            if (products.Contains(orderedProducts.GetProduct()))
                            {
                                if (productCount.ContainsKey(orderedProducts.GetProduct()))
                                {
                                    productCount[orderedProducts.GetProduct()]++;
                                }
                                else
                                {
                                    productCount[orderedProducts.GetProduct()] = 1;
                                }
                            }
                        }
                    }

                }
            }
            return GetTop10Products(productCount);
        }
        private List<Product> GetTop10Products(Dictionary<Product, int> productCount)
        {
            List<Product> topProducts = new List<Product>();

            for (int i = 0; i < 10; i++)
            {
                int highestCount = 0;
                Product topProduct = null;

                foreach (var entry in productCount)
                {
                    if (entry.Value > highestCount)
                    {
                        highestCount = entry.Value;
                        topProduct = entry.Key;
                    }
                }
                if (topProduct == null)
                {
                    break;
                }
               Product product=productManager.GetProductById((int)topProduct.GetId());

                topProducts.Add(product);

                productCount[topProduct] = 0;
            }

            return topProducts;

        }
    }
}
