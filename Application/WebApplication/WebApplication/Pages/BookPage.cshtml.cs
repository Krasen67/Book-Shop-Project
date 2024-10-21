using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    public class ProductPageModel : PageModel
    {
        public Product product { get; set; }
        public Book book { get; set; }
        public IActionResult OnGet(int id)
        {
            GetBook(id);
            if(product == null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }
        public IActionResult OnPostBuyBtn(int id)
        {
            GetBook(id);
            CartDBManager cartDBManager = new CartDBManager();
            CartManager cartManager = new CartManager(cartDBManager);

            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);



            cartManager.InsertToCart(userID, id);

            ViewData["Message"] = "Product added to the cart successfully!";
            return Page();
        }
        private void GetBook(int id)
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            product = productManager.GetProductById(id);

            book = (Book)product;
        }

    }
}
