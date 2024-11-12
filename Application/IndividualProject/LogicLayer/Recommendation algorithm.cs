using DataAccessLayer;
using EntityClassesLayer;


namespace LogicLayer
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
            List<OrderedProducts> allOrderedProducts = FilterOutPreviouslyPurchasedProducts(user.getId(), allOtherUsers);
            recommendedBooks = GetRecommendedProducts(allOtherUsers, allOrderedProducts);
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
        private List<Order> GetOrdersByUserId(int userId,List<User>allUsers)
        {
            List<Order> allOrders = new List<Order>();  
            foreach (User user in allUsers)
            {
                if (user.getId() != userId) //remove this if
                {
                    allOrders.AddRange(orderManager.GetOrdersByUserId(user.getId()));
                }
            }

            return allOrders;
        }
        private List<OrderedProducts> FilterOutPreviouslyPurchasedProducts(int userId, List<User> allUsers)
        {
            List<Order> currentUserOrders = orderManager.GetOrdersByUserId(userId);
            List<Order> otherUsersOrders = GetOrdersByUserId(userId,allUsers);
            List<OrderedProducts> currentUserOrderedProduct=new List<OrderedProducts>();
            List<OrderedProducts> allUsersOrderedProduct= new List<OrderedProducts>();
            // HashSet<OrderedProducts> allUsersOrderedProduct= new HashSet<OrderedProducts>();
            //use disjoin,negation
            //a.ExceptWith

            List<OrderedProducts> allUsersOrderedProductWIthoutRepetiotion=new List<OrderedProducts>();

            foreach (Order order in otherUsersOrders)
            {
                foreach (Order order1 in currentUserOrders)
                {
                    currentUserOrderedProduct = order.GetOrderedProducts();
                    allUsersOrderedProduct = order1.GetOrderedProducts();

                    foreach (OrderedProducts product in currentUserOrderedProduct)
                    {
                        foreach (OrderedProducts product2 in allUsersOrderedProduct)
                        {
                            if (product.GetProduct().GetId() != product2.GetProduct().GetId())
                            {
                               allUsersOrderedProductWIthoutRepetiotion.Add(product2);
                            }
                        }
                    }
                }
            }
            return allUsersOrderedProductWIthoutRepetiotion; // hashset has .ToArray() method.

        }
        private List<Product> GetRecommendedProducts(List<User> users,List<OrderedProducts> allProducts)
        {
            Dictionary<Product,int> productCount = new Dictionary<Product,int>();

            foreach(User user in users)
            {
                foreach(Order order in orderManager.GetOrdersByUserId(user.getId()))
                {
                    foreach(OrderedProducts orderedProducts in order.GetOrderedProducts())
                    {
                        if (allProducts.Contains(orderedProducts))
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

        private List<Product> GetTop10Products(Dictionary<Product,int> productCount)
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
