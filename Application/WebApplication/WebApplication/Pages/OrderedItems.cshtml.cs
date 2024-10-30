using DataAccessLayer;
using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Security.Claims;

namespace WebApplication.Pages
{
    [Authorize]
    public class OrderedItemsModel : PageModel
    {
        public List<Product> orderedItems {  get; set; }= new List<Product>();
        public List<int> productIds { get; set; }
        public List<int> quantitiesOfProducts { get; set; } = new List<int>();
        public User user {  get; set; }

        [BindProperty]
        public string address {  get; set; }    
        
        public OrderedItemsModel()
        {
        }
        public void OnGet()
        {
            FillList();
            CheckUserAddress();
        }
        public IActionResult OnPostPlaceORder()
        {
            FillList();
            if (orderedItems.Count == 0)
            {
                ViewData["BackendError"] = "You dont have any items in the cart.";
                return Page();
            }
                OrderDBManager orderDBManager = new OrderDBManager();
                OrderManager orderManager = new OrderManager(orderDBManager);

                UserDBManager userDBManager = new UserDBManager();
                UserManager userManager = new UserManager(userDBManager);

                CartDBManager cartDBManager = new CartDBManager();
                CartManager cartManager = new CartManager(cartDBManager);

                var userIdClaim = User.FindFirstValue("ID");
                int userID = int.Parse(userIdClaim);

                userManager.InsertUserAddress(userID, address);

                Order order = new Order(userID, orderedItems, quantitiesOfProducts, address);

                orderManager.InsertOrder(order);

                foreach (var product in productIds)
                {
                    cartManager.DeleteProductFromCart(userID, product);
                }

                return RedirectToPage("OrderIsComing");
        }
        private void FillList()
        {
            CartDBManager cartDBManager = new CartDBManager();
            CartManager cartManager = new CartManager(cartDBManager);


            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            productIds = cartManager.GetProductsByUserId(userID);

            foreach (int productId in productIds)
            {
                int quantity = cartManager.GetProductQuantityById(userID, productId);
                quantitiesOfProducts.Add(quantity);
            }

            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            List<int> orderedItemsId = cartManager.GetProductsByUserId(userID);

            foreach (int productId in orderedItemsId)
            {
                orderedItems.Add(productManager.GetProductById(productId));
            }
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
