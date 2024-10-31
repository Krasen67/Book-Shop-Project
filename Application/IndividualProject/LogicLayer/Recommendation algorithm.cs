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
        private List<Product> allBooks=new List<Product>();
        private List<Product> recommendedBooks=new List<Product>();
        private List<User> allUsers=new List<User>();
        private ProductManager productManager=new ProductManager(new ProductDBManager());
        UserManager userManager=new UserManager(new UserDBManager());


        public void FillRecomendedBooks(int userId)
        {
            allBooks=productManager.GetAllProducts();
            allUsers = userManager.GetAllUsers();
            User currentUser=userManager.GetUserById(userId);
            foreach (Product product in allBooks)
            {
                foreach(User user in allUsers)
                {
                    if (userId != user.getId())
                    {

                    }
                } 
            }
        }
    }
}
