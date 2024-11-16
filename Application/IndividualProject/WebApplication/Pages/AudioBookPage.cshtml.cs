using DataAccessLayer;
using EntityClassesLayer;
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

        public Product product { get; set; }
        public AudioBook audioBook { get; set; }

        public AudioBookPageModel(Cart cartManager, ProductManager productManager)
        {
            _cartManager = cartManager;
            _productManager = productManager;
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

            var userIdClaim = User.FindFirstValue("ID");
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userID))
            {
                ViewData["Error"] = "You need to be logged in to an account to buy a product!";
                return Page();
            }
            else
            {
                userID = int.Parse(userIdClaim);
            }

            OrderedProducts orderedProducts= new OrderedProducts(_productManager.GetProductById(id),quantity);

            if (_cartManager.GetProductsByUserId(userID).Count == 0)
            {
                _cartManager.InsertToCart(userID, orderedProducts);
            }
            else
            {
                _cartManager.AddQuantityToProduct(userID, orderedProducts);
            }

            ViewData["Message"] = "Product added to the cart successfully!";

            return Page();
        }
        public void GetAudioBook(int id)
        {
            product = _productManager.GetProductById(id);

            audioBook = (AudioBook)product;
        }
    }
}
