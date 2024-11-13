using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EntityClassesLayer;
using DataAccessLayer;
using LogicLayer.Managers;

namespace WebApplication.Pages
{
    public class ProductsModel : PageModel
    {
        public List<Product> products {  get; set; }

        public ProductsModel()
        {
            products = new List<Product>();
        }
        public void OnGet()
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);
            products= productManager.GetAllProducts();
        }
    }
}
