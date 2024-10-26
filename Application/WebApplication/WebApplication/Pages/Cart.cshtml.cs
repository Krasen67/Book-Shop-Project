using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    [Authorize]
    public class CartModel : PageModel
    {
        public List<Product> products { get; set; }
        public List<int> productIds {  get; set; }
        public List<int> quantities { get; set; }
        public int quantityOfAllProducts { get; set; }

        public CartModel() 
        {
            products = new List<Product>();
            productIds = new List<int>();
            quantities = new List<int>();
        }
        public void OnGet()
        {
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            CartDBManager cartDBManager = new CartDBManager();
            CartManager cartManager=new CartManager(cartDBManager);

            productIds = cartManager.GetProductsByUserId(userID);

            foreach (int productId in productIds)
            {
                int quantity = cartManager.GetProductQuantityById(userID, productId);
                quantities.Add(quantity);

                quantityOfAllProducts = quantityOfAllProducts + quantity;
            }


            FillList();
        }
        public IActionResult OnPostRemoveProduct(int id)
        {
            CartDBManager cartDBManager = new CartDBManager();
            CartManager cartManager = new CartManager(cartDBManager);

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
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            foreach (int productId in productIds)
            {
                Product product= productManager.GetProductById(productId);
                products.Add(product);  
            }
        }
    }
}
