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
        private User currentUser;

        private List<Product> recommendedBooks = new List<Product>();

        public RecommendationAlgorithm(OrderManager orderManager, UserManager userManager, User user, ProductManager productManager)
        {
            this.productManager = productManager;
            this.userManager = userManager;
            this.orderManager = orderManager;
            this.currentUser = user;

            if (GetCurrentUserOrders(currentUser.getId()).Count == 0)
            {
                recommendedBooks = new List<Product>();
                return;
            }

            List<User> allOtherUsers = GetAllOtherUsers();
            Product[] allOtherOrderedProducts = FilterOutPreviouslyPurchasedProducts(allOtherUsers);
            recommendedBooks = GetRecommendedProducts(allOtherUsers, allOtherOrderedProducts);
        }

        //User Managment
        private List<User> GetAllOtherUsers()
        {
            List<User> allUsers = userManager.GetAllActiveUsers();
            List<User> allUsersExceptCurrentOne = new List<User>();

            foreach (User user in allUsers)
            {
                if (user.getId() != currentUser.getId())
                {
                    allUsersExceptCurrentOne.Add(user);
                }
            }
            return allUsersExceptCurrentOne;
        }

        //Order Managment
        private List<Order> GetCurrentUserOrders(int userId)
        {
            return orderManager.GetOrdersByUserId(userManager.GetUserById(userId));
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
        private HashSet<Product> CurrentUserOrderedProducts()
        {
            List<Order> currentUserOrders = orderManager.GetOrdersByUserId(currentUser);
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
        //private HashSet<Product> OtherUsersOrderedProducts()
        //{
        //    List<Order> otherUsersOrders = GetAllOtherOrders(GetAllOtherUsers());
        //    HashSet<Product> otherUsersOrderedProducts = new HashSet<Product>();

        //    FillingOrderLists(otherUsersOrders,otherUsersOrderedProducts);

        //    return otherUsersOrderedProducts;
        //}
        //private void FillingOrderLists(List<Order> orders,HashSet<Product> orderedProducts)
        //{
        //    foreach (Order order in orders)
        //    {
        //        foreach (CartItem product in order.GetItemsInOrder())
        //        {
        //            orderedProducts.Add(product.GetProduct());
        //        }
        //    }
        //}

        //Recommendation logic
        public List<Product> GetRecommendedBooks() { return recommendedBooks; }
        private Product[] FilterOutPreviouslyPurchasedProducts(List<User> allOtherUsers)
        {
            List<Order> currentUserOrders = GetCurrentUserOrders(currentUser.getId());
            if (currentUserOrders.Count > 0)
            {
                HashSet<Product> currentUserOrderedProduct = CurrentUserOrderedProducts();
                HashSet<Product> recommendedProductsBasedOnSimilarities = FindSimilarityBetweenUsers(allOtherUsers);
                //HashSet<Product> allOtherUsersOrderedProduct = OtherUsersOrderedProducts();

                recommendedProductsBasedOnSimilarities.ExceptWith(currentUserOrderedProduct);

                return recommendedProductsBasedOnSimilarities.ToArray();
            }
            return null;
        }
        private HashSet<Product> FindSimilarityBetweenUsers(List<User> allOtherUsers)
        {
            HashSet<Product> recommendedProductsBasedOnSimilarities = new HashSet<Product>();
            Dictionary<Product, int> productsAndTheirPoints = new Dictionary<Product, int>();
            foreach (User user in allOtherUsers)
            {
                bool similarity = false;
                int similarityPoints = 0;
                foreach (Order OtherUserOrder in orderManager.GetOrdersByUserId(user))
                {
                    foreach (CartItem otherUserCartItem in OtherUserOrder.GetItemsInOrder())
                    {
                        foreach (Order currentUserOrder in orderManager.GetOrdersByUserId(currentUser))
                        {
                            foreach (CartItem currentUserCartItem in currentUserOrder.GetItemsInOrder())
                            {
                                if (currentUserOrder.GetItemsInOrder().Contains(otherUserCartItem))
                                {
                                    similarity = true;
                                    similarityPoints++;
                                }
                            }
                        }
                    }
                }
                if (similarity)
                {
                    foreach (Order otherUserOrder in orderManager.GetOrdersByUserId(user))
                    {
                        foreach(Order currentUserOrder in orderManager.GetOrdersByUserId(currentUser))
                        {
                            foreach (CartItem otherUserCartItem in otherUserOrder.GetItemsInOrder())
                            {
                                foreach (CartItem currentUserCartItem in currentUserOrder.GetItemsInOrder())
                                {
                                    if (productsAndTheirPoints.ContainsKey(otherUserCartItem.GetProduct()))
                                    {
                                        productsAndTheirPoints[otherUserCartItem.GetProduct()] += similarityPoints;
                                    }
                                    else
                                    {
                                        if (productsAndTheirPoints.Count > 10)
                                        {
                                            
                                            break;
                                        }
                                        productsAndTheirPoints[otherUserCartItem.GetProduct()]= similarityPoints;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            for (int i = 0; i < 10; i++)
            {
                Product topProduct = null;
                int maxPoints = int.MinValue;

                foreach (var entry in productsAndTheirPoints)
                {
                    if (!recommendedProductsBasedOnSimilarities.Contains(entry.Key) && entry.Value > maxPoints)
                    {
                        topProduct = entry.Key;
                        maxPoints = entry.Value;
                    }
                }

                if (topProduct != null)
                {
                    recommendedProductsBasedOnSimilarities.Add(topProduct);
                }
                else
                {
                    break; // No more products to add
                }
            }

            return recommendedProductsBasedOnSimilarities;
        }
        private List<Product> GetRecommendedProducts(List<User> users, Product[] allProducts)
        {
            Dictionary<Product, int> productCount = new Dictionary<Product, int>();
            List<Product> currentUserBoughtProducts = new List<Product>();
            List<Product> similiaritiesWithOtherUsers = new List<Product>();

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
                Product product = productManager.GetProductById((int)topProduct.GetId());

                topProducts.Add(product);

                productCount[topProduct] = 0;
            }

            return topProducts;

        }
    }
}
