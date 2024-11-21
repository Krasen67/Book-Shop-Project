using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    [Authorize(Roles = "User")]
    public class CartModel : PageModel
    {
        private readonly Cart _cartManager;
        private readonly UserManager userManager;
        private readonly ProductManager productManager;

        public List<CartItem> cartItems { get; set; }
        public int quantityOfAllProducts { get; set; }

        public CartModel(Cart cartManager, UserManager userManager, ProductManager productManager)
        {
            this._cartManager = cartManager;
            cartItems = new List<CartItem>();
            this.userManager = userManager;
            this.productManager = productManager;
        }

        public void OnGet()
        {
             FillList();


            foreach (CartItem product in cartItems)
            {
                int quantity = product.GetQuantity();

                quantityOfAllProducts = quantityOfAllProducts + quantity;
            }


        }
        public IActionResult OnPostRemoveProduct(int id)
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User currentUser=userManager.GetUserById(userID);

            Product product=productManager.GetProductById(userID);

            _cartManager.DeleteProductFromCart(currentUser, product);


            ViewData["Message"] = "Product removed from the cart successfully!";
            OnGet();
            return Page();
        }
        public IActionResult OnPostFinalizeOrder()
        {
           return RedirectToPage("OrderedItems");
        }

        public void FillList()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

           cartItems=_cartManager.GetProductsByUserId(userID);
        }
    }
}
