using DataAccessLayer;
using EntityClassesLayer;
using EntityClassesLayer.Enums;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    public class AudioBookPageModel : PageModel
    {
        private readonly Cart _cartManager;
        private readonly ProductManager _productManager;
        private readonly UserManager _userManager;

        public Product product { get; set; }
        public AudioBook audioBook { get; set; }

        public AudioBookPageModel(Cart cartManager, ProductManager productManager, UserManager userManager)
        {
            _cartManager = cartManager;
            _productManager = productManager;
            _userManager = userManager;
        }

        public IActionResult OnGet(int id)
        {
            GetAudioBook(id);
            if (product == null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }
        public IActionResult OnPostBuyBtn(int id,int quantity)
        {
            GetAudioBook(id);

            User currentUser;

            var userIdClaim = User.FindFirstValue("ID");
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userID))
            {
                ViewData["Error"] = "You need to be logged in to an account to buy a product!";
                return Page();
            }
            else
            {
                userID = int.Parse(userIdClaim);
                currentUser=_userManager.GetUserById(userID);
            }

            CartItem cartItem = new CartItem(_productManager.GetProductById(id), quantity);
            if (audioBook.GetAvailability() == Availability.Out_of_stock)
            {
                ViewData["Error"] = $"{audioBook.GetTitle()} is out of stock.";
                return Page();
            }
            if (audioBook.GetQuantity() < quantity)
            {
                ViewData["Error"] = "Not enough books in stock!";
                return Page();
            }
            else
            {
                if (_cartManager.GetProductsByUserId(userID).Count == 0)
                {
                    _cartManager.InsertToCart(currentUser, cartItem);
                }
                else
                {
                    _cartManager.AddQuantityToProduct(currentUser, cartItem);
                }

                ViewData["Message"] = "Product added to the cart successfully!";
            }

            return Page();
        }
        public void GetAudioBook(int id)
        {
            product = _productManager.GetProductById(id);

            audioBook = (AudioBook)product;
        }
    }
}
