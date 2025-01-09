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

        public string selectedGenre { get; set; }
        public string selectedType { get; set; }
        public string searchText { get; set; }



        public ProductsModel(ProductManager productManager, UserManager userManager)
        {
            products = new List<Product>();
            this._productManager = productManager;
            this.userManager = userManager;

            filterClass= new FilterClass();     
            filters = new List<string>();
            filteredProducts= new List<Product>();
        }
        public void OnGet(string searchTXT=null, string selectedGenre=null, string selectedType = null, int pageNumber = 1)
        {
            if (!string.IsNullOrEmpty(selectedGenre) || !string.IsNullOrEmpty(selectedType))
            {
                FiltersApplied = true;
                this.selectedType = selectedType;
                this.selectedGenre = selectedGenre;
            }
            if (!string.IsNullOrEmpty(searchTXT))
            {
                this.searchText = searchTXT;
            }

            if (User.Identity != null && !User.Identity.IsAuthenticated)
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

            if (FiltersApplied)
            {
                //fill list
                FilterByGenre(selectedGenre);
                FilterByType(selectedType);

                // Paginate from filteredProducts
                int startIndex = (pageNumber - 1) * itemsPerPage;

                int totalItems = filteredProducts.Count;
                TotalPages = (int)Math.Ceiling((double)totalItems / itemsPerPage);

                // Create a subset of filteredProducts for the current page
                var paginatedFilteredProducts = new List<Product>();
                for (int i = startIndex; i < startIndex + itemsPerPage && i < filteredProducts.Count; i++)
                {
                    paginatedFilteredProducts.Add(filteredProducts[i]);
                }

                // Assign the subset of filteredProducts to the filteredProducts list
                filteredProducts = paginatedFilteredProducts;              // Calculate total pages based on filtered products.
                
            }
            else if(!string.IsNullOrEmpty(searchText))
            {
                products = _productManager.GetProductsByName(searchText);
                products = RemoveInactiveProducts(products);

                int startIndex = (pageNumber - 1) * itemsPerPage;

                int totalItems = products.Count;
                TotalPages = (int)Math.Ceiling((double)totalItems / itemsPerPage);

                // Create a subset of filteredProducts for the current page
                var paginatedSearchedProducts = new List<Product>();
                for (int i = startIndex; i < startIndex + itemsPerPage && i < products.Count; i++)
                {
                    paginatedSearchedProducts.Add(products[i]);
                }

                // Assign the subset of filteredProducts to the filteredProducts list
                products = paginatedSearchedProducts;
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

                products = _productManager.GetProductsWithPagination(pageNumber, itemsPerPage);
                // Calculate total pages based on all products.
                int totalItems = _productManager.GetAllActiveProducts().Count;
                TotalPages = (int)Math.Ceiling(totalItems / (double)itemsPerPage);
            

            CurrentPage = pageNumber;
        }

        public IActionResult OnPostSearchBTN(string searchTXT)
        {
            if (!string.IsNullOrEmpty(searchTXT))
            {
                searchText = searchTXT;

                products= _productManager.GetProductsByName(searchTXT);
                products=RemoveInactiveProducts(products);
                OnGet();
                return Page();
            }
            OnGet();
            return Page();
        }
        public IActionResult OnPostFilterBooks(string selectedGenre, string selectedType)
        {
            this.selectedGenre = selectedGenre;
            this.selectedType = selectedType;


            FilterByGenre(selectedGenre);
            FilterByType(selectedType);

            OnGet();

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

            selectedGenre = null;
            selectedType = null;

            OnGet();
        }


    }
}
