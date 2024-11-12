using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Identity;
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
        public IActionResult OnPostBuyBtn(int id,int quantity)
        {
            GetBook(id);
            CartDBManager cartDBManager = new CartDBManager();
            Cart cartManager = new Cart(cartDBManager);

            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            //if (!int.TryParse(userID, out userIdClaim))
            //{
                
            //}


            CheckUser(userID);

            OrderedProducts orderedProducts = new OrderedProducts(productManager.GetProductById(id), quantity);

            if (cartManager.GetProductsByUserId(userID).Count==0) 
            {
                cartManager.InsertToCart(userID, orderedProducts);
            }
            else
            {
                cartManager.AddQuantityToProduct(userID,orderedProducts);
            }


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
        private IActionResult CheckUser(int id)
        {
            if (id == null)
            {
                ViewData["BackendError"] = "You need to login to add a product to the cart";
                return Page();
            }
            return Page();
        }

    }
}
