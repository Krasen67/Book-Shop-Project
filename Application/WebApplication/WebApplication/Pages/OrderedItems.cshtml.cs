using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace WebApplication.Pages
{
    public class OrderedItemsModel : PageModel
    {
        public List<Product> orderedItems {  get; set; }
        public List<int> productIds { get; set; }
        public List<int> quantitiesOfProducts { get; set; }
        
        public OrderedItemsModel()
        {
            orderedItems = new List<Product>();
            quantitiesOfProducts = new List<int>();
        }
        public void OnGet()
        {
            FillList();
        }
        private void FillList()
        {
            CartDBManager cartDBManager = new CartDBManager();
            CartManager cartManager = new CartManager(cartDBManager);


            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            productIds = cartManager.GetProductsByUserId(userID);

            foreach (int productId in productIds)
            {
                int quantity = cartManager.GetProductQuantityById(userID, productId);
                quantitiesOfProducts.Add(quantity);
            }

            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            List<int> orderedItemsId = cartManager.GetProductsByUserId(userID);

            foreach (int productId in orderedItemsId)
            {
                orderedItems.Add(productManager.GetProductById(productId));
            }
        }
    }
}
