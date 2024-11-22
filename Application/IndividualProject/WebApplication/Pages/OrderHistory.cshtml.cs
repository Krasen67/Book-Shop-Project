using EntityClassesLayer;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    [Authorize(Roles = "User")]
    public class OrderHistoryModel : PageModel
    {
        private readonly OrderManager orderManager;
        private readonly UserManager userManager;
        public readonly ProductManager productManager;

        public List<Order> orders;
        public List<CartItem> cartItems;

        public OrderHistoryModel(OrderManager orderManager,UserManager userManager, ProductManager productManager)
        {
            this.orderManager = orderManager;
            this.userManager = userManager;
            this.productManager = productManager;

            orders = new List<Order>();
            cartItems = new List<CartItem>();
            
        }

        public void OnGet()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User currentUser = userManager.GetUserById(userID);

            orders = orderManager.GetOrdersByUserId(currentUser);
        }
        
    }
}
