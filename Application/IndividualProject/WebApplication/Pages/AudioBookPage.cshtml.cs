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
        public Product product { get; set; }
        public AudioBook audioBook { get; set; }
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
            CartDBManager cartDBManager = new CartDBManager();
            Cart cartManager = new Cart(cartDBManager);

            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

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

            OrderedProducts orderedProducts= new OrderedProducts(productManager.GetProductById(id),quantity);

            if (cartManager.GetProductsByUserId(userID).Count == 0)
            {
                cartManager.InsertToCart(userID, orderedProducts);
            }
            else
            {
                cartManager.AddQuantityToProduct(userID, orderedProducts);
            }

            ViewData["Message"] = "Product added to the cart successfully!";

            return Page();
        }
        public void GetAudioBook(int id)
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            product = productManager.GetProductById(id);

            audioBook = (AudioBook)product;
        }
    }
}
