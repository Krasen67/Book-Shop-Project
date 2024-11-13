using DataAccessLayer;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Security.Claims;

namespace WebApplication.Pages
{
    [Authorize(Roles = "User")]
    public class OrderedItemsModel : PageModel
    {
        public List<OrderedProducts> OrderedProducts { get; set; }
        public User user {  get; set; }

        [BindProperty]
        public string address {  get; set; }    
        
        public OrderedItemsModel()
        {
            OrderedProducts = new List<OrderedProducts>();
        }
        public void OnGet()
        {
            FillList();
            CheckUserAddress();
        }
        public IActionResult OnPostPlaceORder()
        {
            FillList();
            if (OrderedProducts.Count == 0)
            {
                ViewData["BackendError"] = "You dont have any items in the cart.";
                return Page();
            }
                OrderDBManager orderDBManager = new OrderDBManager();
                OrderManager orderManager = new OrderManager(orderDBManager);

                UserDBManager userDBManager = new UserDBManager();
                UserManager userManager = new UserManager(userDBManager);

                CartDBManager cartDBManager = new CartDBManager();
                Cart cartManager = new Cart(cartDBManager);

                var userIdClaim = User.FindFirstValue("ID");
                int userID = int.Parse(userIdClaim);

                userManager.InsertUserAddress(userID, address);

                Order order = new Order(userID, OrderedProducts, address);

                orderManager.InsertOrder(order);

                foreach (var product in OrderedProducts)
                {
                    cartManager.DeleteProductFromCart(userID, (int)product.GetProduct().GetId());
                }

                return RedirectToPage("OrderIsComing");
        }
        private void FillList()
        {
            CartDBManager cartDBManager = new CartDBManager();
            Cart cartManager = new Cart(cartDBManager);


            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            OrderedProducts = cartManager.GetProductsByUserId(userID);

        }
        private IActionResult CheckUserAddress()
        {
            UserDBManager userDBManager = new UserDBManager();
            UserManager userManager = new UserManager(userDBManager);

            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User user=userManager.GetUserById(userID);

            if (user.GetAddress() == null)
            {
                ViewData["BackendError"] = "Enter an address for the delivery.";
                return Page();
            }
            else
            {
                address = user.GetAddress();
            }

            return Page();
        }
    }
}
