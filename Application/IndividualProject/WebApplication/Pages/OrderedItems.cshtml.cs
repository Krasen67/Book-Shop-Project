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
        private readonly Cart _cartManager;
        private readonly OrderManager _orderManager;
        private readonly UserManager  _userManager;

        public List<CartItem> CartItems { get; set; }
        public User user {  get; set; }

        [BindProperty]
        public string address {  get; set; }    
        
        public OrderedItemsModel(Cart cartManager,OrderManager orderManager,UserManager userManager)
        {
            CartItems = new List<CartItem>();
            _cartManager = cartManager;
            _orderManager = orderManager;
            _userManager = userManager;
        }
        public void OnGet()
        {
            FillList();
            CheckUserAddress();
        }
        public IActionResult OnPostPlaceORder()
        {
            FillList();
            if (CartItems.Count == 0)
            {
                ViewData["BackendError"] = "You dont have any items in the cart.";
                return Page();
            }

                var userIdClaim = User.FindFirstValue("ID");
                int userID = int.Parse(userIdClaim);
                
                User currentUser=_userManager.GetUserById(userID);
                _userManager.InsertUserAddress(currentUser);

                User user=_userManager.GetUserById(userID);

                Order order = new Order(user, CartItems, address);

                _orderManager.InsertOrder(order);

                foreach (var product in CartItems)
                {
                    _cartManager.DeleteProductFromCart(userID, (int)product.GetProduct().GetId());
                }

                return RedirectToPage("OrderIsComing");
        }
        private void FillList()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            CartItems = _cartManager.GetProductsByUserId(userID);

        }
        private IActionResult CheckUserAddress()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User user=_userManager.GetUserById(userID);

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
