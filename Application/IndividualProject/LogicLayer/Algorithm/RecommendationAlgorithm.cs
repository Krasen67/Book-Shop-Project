using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;


namespace LogicLayer.Algorithm
{
    public class RecommendationAlgorithm
    {
        private UserManager userManager;
        private OrderManager orderManager;
        private ProductManager productManager;
        private List<Product> recommendedBooks = new List<Product>();

        public RecommendationAlgorithm(User user,UserManager userManager,OrderManager orderManager,ProductManager productManager)
        {
            this.userManager = userManager;
            this.orderManager = orderManager;
            this.productManager = productManager;

            List<User> allOtherUsers = GetAllOtherUsers(user.getId());
            Product[] allOtherOrderedProducts = FilterOutPreviouslyPurchasedProducts(user.getId(), allOtherUsers);
            recommendedBooks = GetRecommendedProducts(allOtherUsers, allOtherOrderedProducts);
        }

        public List<Product> GetRecommentedBooks() { return recommendedBooks; }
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
        private List<Order> GetAllOtherOrders(List<User> allOtherUsers)
        {
            List<Order> allOrders=new List<Order>();
            foreach (User user in allOtherUsers)
            {
                List<Order> userOrders = orderManager.GetOrdersByUserId(user.getId());
                foreach(Order order in userOrders)
                {
                    allOrders.Add(order);
                }
            }

            return allOrders;
        }
        private Product[] FilterOutPreviouslyPurchasedProducts(int userId, List<User> allOtherUsers)
        {
            List<Order> currentUserOrders = orderManager.GetOrdersByUserId(userId);
            List<Order> otherUsersOrders = GetAllOtherOrders(allOtherUsers);

            HashSet<Product> currentUserOrderedProduct = new HashSet<Product>();
            HashSet<Product> allOtherUsersOrderedProduct = new HashSet<Product>();

            foreach (Order order in currentUserOrders)
            {
                foreach (OrderedProducts product in order.GetOrderedProducts())
                {
                    currentUserOrderedProduct.Add(product.GetProduct());
                }
            }

            foreach (Order order in otherUsersOrders)
            {
                foreach (OrderedProducts product in order.GetOrderedProducts())
                {
                    allOtherUsersOrderedProduct.Add(product.GetProduct());
                }
            }

            allOtherUsersOrderedProduct.ExceptWith(currentUserOrderedProduct);


            return allOtherUsersOrderedProduct.ToArray(); // hashset has .ToArray() method.

        }
        private List<Product> GetRecommendedProducts(List<User> users, Product[] allProducts)
        {
            Dictionary<Product, int> productCount = new Dictionary<Product, int>();
            List<Product> products = allProducts.ToList();

            foreach (User user in users)
            {
                foreach (Order order in orderManager.GetOrdersByUserId(user.getId()))
                {
                    foreach (OrderedProducts orderedProducts in order.GetOrderedProducts())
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
