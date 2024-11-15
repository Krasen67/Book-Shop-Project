using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;


namespace LogicLayer.Algorithm
{
    public class Recommendation_algorithm
    {
        private UserManager userManager = new UserManager(new UserDBManager());
        private OrderManager orderManager = new OrderManager(new OrderDBManager());
        private ProductManager productManager = new ProductManager(new ProductDBManager());

        private List<Product> recommendedBooks = new List<Product>();

        public Recommendation_algorithm(User user)
        {
            List<User> allOtherUsers = GetAllOtherUsers(user.getId());
            OrderedProducts[] allOtherOrderedProducts = FilterOutPreviouslyPurchasedProducts(user.getId(), allOtherUsers);
            recommendedBooks = GetRecommendedProducts(allOtherUsers, allOtherOrderedProducts);
        }


        //public List<Product> FillRecommendedBooks(User )
        //{
        //    List<User> allOtherUsers = GetAllOtherUsers(userId);
        //    List<OrderedProducts> allOrderedProducts = FilterOutPreviouslyPurchasedProducts(userId,allOtherUsers);
        //    recommendedBooks=GetRecommendedProducts(allOtherUsers, allOrderedProducts);

        //    return recommendedBooks;
        //}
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
            List<Order> allOrders = new List<Order>();
            foreach (User user in allOtherUsers)
            {
                allOrders.AddRange(orderManager.GetOrdersByUserId(user.getId()));
            }

            return allOrders;
        }
        private OrderedProducts[] FilterOutPreviouslyPurchasedProducts(int userId, List<User> allOtherUsers)
        {
            List<Order> currentUserOrders = orderManager.GetOrdersByUserId(userId);
            List<Order> otherUsersOrders = GetAllOtherOrders(allOtherUsers);
            //List<OrderedProducts> currentUserOrderedProduct=new List<OrderedProducts>();
            //List<OrderedProducts> allUsersOrderedProduct= new List<OrderedProducts>();
            HashSet<OrderedProducts> currentUserOrderedProduct = new HashSet<OrderedProducts>();
            HashSet<OrderedProducts> allOtherUsersOrderedProduct = new HashSet<OrderedProducts>();

            // HashSet<OrderedProducts> allUsersOrderedProduct= new HashSet<OrderedProducts>();
            //use disjoin,negation
            //a.ExceptWith

            foreach (Order order in currentUserOrders)
            {
                foreach (OrderedProducts product in order.GetOrderedProducts())
                {
                    currentUserOrderedProduct.Add(product);
                }
            }

            foreach (Order order in otherUsersOrders)
            {
                foreach (OrderedProducts product in order.GetOrderedProducts())
                {
                    allOtherUsersOrderedProduct.Add(product);
                }
            }

            //foreach (Order order in otherUsersOrders)
            //{
            //    foreach (Order order1 in currentUserOrders)
            //    {
            //        currentUserOrderedProduct = order.GetOrderedProducts().ToHashSet();
            //        allOtherUsersOrderedProduct = order1.GetOrderedProducts().ToHashSet();
            //    }
            //}

            allOtherUsersOrderedProduct.ExceptWith(currentUserOrderedProduct);


            return allOtherUsersOrderedProduct.ToArray(); // hashset has .ToArray() method.

        }
        private List<Product> GetRecommendedProducts(List<User> users, OrderedProducts[] allProducts)
        {
            Dictionary<Product, int> productCount = new Dictionary<Product, int>();
            List<OrderedProducts> products = allProducts.ToList();

            foreach (User user in users)
            {
                foreach (Order order in orderManager.GetOrdersByUserId(user.getId()))
                {
                    foreach (OrderedProducts orderedProducts in order.GetOrderedProducts())
                    {
                        if (products.Contains(orderedProducts))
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


                topProducts.Add(topProduct);

                productCount[topProduct] = 0;
            }

            return topProducts;

        }
    }
}
