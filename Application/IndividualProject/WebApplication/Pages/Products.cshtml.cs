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

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public List<Product> products {  get; set; }

        public ProductsModel(ProductManager productManager, UserManager userManager)
        {
            products = new List<Product>();
            this._productManager = productManager;
            this.userManager = userManager;
        }
        public void OnGet(int pageNumber = 1)
        {
            if(User.Identity != null && !User.Identity.IsAuthenticated)
            {
                IndexWhenNotLoggedIn(pageNumber);
            }
            else
            {
                Index(pageNumber);
            }
        }
        public void Index(int pageNumber = 1)
        {
            int itemsPerPage = 9;
            products = _productManager.GetProductsWithPagination(pageNumber, itemsPerPage);

            int totalItems = _productManager.GetAllProducts().Count;
            TotalPages = (int)Math.Ceiling(totalItems / (double)itemsPerPage);

            CurrentPage = pageNumber;
        }
        public void IndexWhenNotLoggedIn(int pageNumber = 1)
        {
            int itemsPerPage = 12;
            products = _productManager.GetProductsWithPagination(pageNumber, itemsPerPage);

            int totalItems = _productManager.GetAllProducts().Count;
            TotalPages = (int)Math.Ceiling(totalItems / (double)itemsPerPage);

            CurrentPage = pageNumber;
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
