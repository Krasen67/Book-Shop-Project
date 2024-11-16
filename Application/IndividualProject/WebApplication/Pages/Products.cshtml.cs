using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EntityClassesLayer;
using DataAccessLayer;
using LogicLayer.Managers;

namespace WebApplication.Pages
{
    public class ProductsModel : PageModel
    {
        private readonly ProductManager _productManager;

        public List<Product> products {  get; set; }

        public ProductsModel(ProductManager productManager)
        {
            products = new List<Product>();
            this._productManager = productManager;
        }
        public void OnGet()
        {
            products= _productManager.GetAllProducts();
        }
    }
}
