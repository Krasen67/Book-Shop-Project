using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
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
        public IActionResult OnPostBuyBtn(int id)
        {
            GetAudioBook(id);
            CartDBManager cartDBManager = new CartDBManager();
            CartManager cartManager = new CartManager(cartDBManager);

            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);



            cartManager.InsertToCart(userID, id);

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
