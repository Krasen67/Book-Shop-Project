using DataAccessLayer;
using EntityClassesLayer;
using EntityClassesLayer.Enums;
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
        private readonly UserManager userManager;

        public Product product { get; set; }
        public Book book { get; set; }

        public ProductPageModel(ProductManager productManager, Cart cart, UserManager userManager)
        {
            _productManager = productManager;
            _cart = cart;
            this.userManager = userManager;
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

            User currentUser=userManager.GetUserById(userID);

            CartItem cartItem = new CartItem(_productManager.GetProductById(id), quantity);
            if (book.GetAvailability() == Availability.Out_of_stock)
            {
                ViewData["Error"] = $"{book.GetTitle()} is out of stock.";
                return Page();
            }
            if (book.GetQuantity() < quantity)
            {
                ViewData["Error"] = "Not enough books in stock!";
                return Page();
            }
            else
            {
                if (_cart.GetProductsByUserId(userID).Count == 0)
                {
                    _cart.InsertToCart(currentUser, cartItem);
                }
                else
                {
                    _cart.AddQuantityToProduct(currentUser, cartItem);
                }

                ViewData["Message"] = "Product added to the cart successfully!";
                return Page();
            }
        }
        private void GetBook(int id)
        {
            product = _productManager.GetProductById(id);

            book = (Book)product;
        }


    }
}
