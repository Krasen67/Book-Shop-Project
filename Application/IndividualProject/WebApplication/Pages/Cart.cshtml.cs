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

        public List<CartItem> cartItems { get; set; }
        public int quantityOfAllProducts { get; set; }

        public CartModel(Cart cartManager)
        {
            this._cartManager = cartManager;
            cartItems = new List<CartItem>();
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

            _cartManager.DeleteProductFromCart(userID, id);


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
