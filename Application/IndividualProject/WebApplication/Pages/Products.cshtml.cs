using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EntityClassesLayer;
using DataAccessLayer;
using LogicLayer.Managers;
using System.Security.Claims;
using LogicLayer.Strategy_design_pattern;

namespace WebApplication.Pages
{
    public class ProductsModel : PageModel
    {
        private readonly ProductManager _productManager;
        private readonly UserManager userManager;

        public List<Product> products {  get; set; }

        public ProductsModel(ProductManager productManager, UserManager userManager)
        {
            products = new List<Product>();
            this._productManager = productManager;
            this.userManager = userManager;
        }
        public void OnGet()
        {
            products= _productManager.GetAllProducts();
        }
        public IActionResult OnPostSearchBTN(string searchTXT)
        {
            if (!string.IsNullOrEmpty(searchTXT))
            {
               products= _productManager.GetProductsByName(searchTXT);
                return Page();
            }
            OnGet();
            return Page();
        }
        public IActionResult OnPostFilterByGenre(string selectedGenre)
        {
            IFilterStrategy filterStrategy = new GenreFilter(_productManager);

            if (!string.IsNullOrEmpty(selectedGenre))
            {
                    products = filterStrategy.GetFilteredProducts(selectedGenre);
                    return Page();       
            }
                OnGet();
                return Page();
        }
        public IActionResult OnPostFilterByType(string selectedType)
        {
            IFilterStrategy filterStrategy = new TypeFilter(_productManager);

            if (!string.IsNullOrEmpty(selectedType))
            {
                products = filterStrategy.GetFilteredProducts(selectedType);
                return Page();
            }
            OnGet();
            return Page();
        }
        public void OnPostResetBTN()
        {
            OnGet();
        }
    }
}
