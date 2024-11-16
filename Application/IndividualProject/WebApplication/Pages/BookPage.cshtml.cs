using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    public class ProductPageModel : PageModel
    {
        private readonly ProductManager _productManager;
        private readonly Cart _cart;

        public Product product { get; set; }
        public Book book { get; set; }

        public ProductPageModel(ProductManager productManager, Cart cart)
        {
            _productManager = productManager;
            _cart = cart;
        }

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



            OrderedProducts orderedProducts = new OrderedProducts(_productManager.GetProductById(id), quantity);

            if (_cart.GetProductsByUserId(userID).Count==0) 
            {
                _cart.InsertToCart(userID, orderedProducts);
            }
            else
            {
                _cart.AddQuantityToProduct(userID,orderedProducts);
            }


             ViewData["Message"] = "Product added to the cart successfully!";
            return Page();
        }
        private void GetBook(int id)
        {
            product = _productManager.GetProductById(id);

            book = (Book)product;
        }


    }
}
