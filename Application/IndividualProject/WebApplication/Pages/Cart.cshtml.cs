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
        public List<OrderedProducts> orderedProducts { get; set; }
        public int quantityOfAllProducts { get; set; }

        public CartModel() 
        {
            orderedProducts = new List<OrderedProducts>();
        }
        public void OnGet()
        {
             FillList();


            foreach (OrderedProducts product in orderedProducts)
            {
                int quantity = product.GetQuantity();

                quantityOfAllProducts = quantityOfAllProducts + quantity;
            }


        }
        public IActionResult OnPostRemoveProduct(int id)
        {
            CartDBManager cartDBManager = new CartDBManager();
            Cart cartManager = new Cart(cartDBManager);

            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            cartManager.RemoveProductFromCart(userID, id);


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
            CartDBManager cartDBManager = new CartDBManager();
            Cart cartManager = new Cart(cartDBManager);

            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

           orderedProducts=cartManager.GetProductsByUserId(userID);
        }
    }
}
