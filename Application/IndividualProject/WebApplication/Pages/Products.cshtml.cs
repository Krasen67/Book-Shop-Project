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
        private readonly FilterClass filterClass;
        public bool FiltersApplied { get; set; }
        List<string> filters;

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public List<Product> products {  get; set; }
        public List<Product> filteredProducts { get; set; }


        public ProductsModel(ProductManager productManager, UserManager userManager)
        {
            products = new List<Product>();
            this._productManager = productManager;
            this.userManager = userManager;

            filterClass= new FilterClass();     
            filters = new List<string>();
            filteredProducts= new List<Product>();
        }
        public void OnGet(int pageNumber = 1)
        {
            if(User.Identity != null && !User.Identity.IsAuthenticated)
            {
                IndexWhenNotLoggedIn(pageNumber);
            }
            else
            {
                if (User.IsInRole("Admin"))
                {
                    IndexWhenNotLoggedIn(pageNumber);
                }
                else
                {
                    Index(pageNumber);
                }
            }
        }
        public void Index(int pageNumber = 1)
        {
            int itemsPerPage = 9;

            if (filteredProducts.Count > 0)
            {
                products = filteredProducts.Skip((pageNumber - 1) * itemsPerPage).Take(itemsPerPage).ToList();
                // Calculate total pages based on filtered products.
                int totalItems = filteredProducts.Count;
                TotalPages = (int)Math.Ceiling(totalItems / (double)itemsPerPage);
            }
            else
            {
                products = _productManager.GetProductsWithPagination(pageNumber, itemsPerPage);
                // Calculate total pages based on all products.
                int totalItems = _productManager.GetAllActiveProducts().Count;
                TotalPages = (int)Math.Ceiling(totalItems / (double)itemsPerPage);
            }

            CurrentPage = pageNumber;
        }

        public void IndexWhenNotLoggedIn(int pageNumber = 1)
        {
            int itemsPerPage = 12;

            // If filtered products exist, use them for pagination; otherwise, use all products.
            if (filteredProducts.Count > 0)
            {
                products = filteredProducts.Skip((pageNumber - 1) * itemsPerPage).Take(itemsPerPage).ToList();
                // Calculate total pages based on filtered products.
                int totalItems = filteredProducts.Count;
                TotalPages = (int)Math.Ceiling(totalItems / (double)itemsPerPage);
            }
            else
            {
                products = _productManager.GetProductsWithPagination(pageNumber, itemsPerPage);
                // Calculate total pages based on all products.
                int totalItems = _productManager.GetAllActiveProducts().Count;
                TotalPages = (int)Math.Ceiling(totalItems / (double)itemsPerPage);
            }

            CurrentPage = pageNumber;
        }

        public IActionResult OnPostSearchBTN(string searchTXT)
        {
            if (!string.IsNullOrEmpty(searchTXT))
            {
                products= _productManager.GetProductsByName(searchTXT);
                products=RemoveInactiveProducts(products);
                return Page();
            }
            OnGet();
            return Page();
        }
        public IActionResult OnPostFilterBooks(string selectedGenre, string selectedType)
        {
            OnGet();

            FilterByGenre(selectedGenre);
            FilterByType(selectedType);
            
            return Page();
        }
        private void FilterByGenre(string selectedGenre)
        {
            if (!string.IsNullOrEmpty(selectedGenre))
            {
                FiltersApplied = true;

                filterClass.AddStrategy(new GenreFilter(selectedGenre));

                filters.Add(selectedGenre);

                if (filterClass.StrategyCount() > 1)
                {
                    filteredProducts = filterClass.ExecuteStrategies(filteredProducts, filters);
                }
                else
                {
                    filteredProducts = filterClass.ExecuteStrategies(_productManager.GetAllActiveProducts(), filters);
                }
                filteredProducts=RemoveInactiveProducts(filteredProducts);
            }
        }
        private void FilterByType(string selectedType)
        {
            if (!string.IsNullOrEmpty(selectedType))
            {
                FiltersApplied = true;

                filterClass.AddStrategy(new TypeFilter(selectedType));

                filters.Add(selectedType);

                if (filterClass.StrategyCount()>1)
                {
                    filteredProducts = filterClass.ExecuteStrategies(filteredProducts, filters);
                }
                else
                {
                    filteredProducts = filterClass.ExecuteStrategies(_productManager.GetAllActiveProducts(), filters);
                }
                filteredProducts = RemoveInactiveProducts(filteredProducts);
            }
        }
        private List<Product> RemoveInactiveProducts(List<Product> products)
        {
            List<Product> activeProducts = new List<Product>();
            foreach (Product product in products)
            {
                if (product.GetStatus() != "Inactive")
                {
                    activeProducts.Add(product);
                }
            }
            return activeProducts;
        }
        public void OnPostResetBTN()
        {
            FiltersApplied = false;
            filterClass.ClearStrategies();

            OnGet();
        }


    }
}
