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
            var userIdClaim = User.FindFirstValue("ID");
            int userID = int.Parse(userIdClaim);

            User currentUser = userManager.GetUserById(userID);

            if (!string.IsNullOrEmpty(selectedGenre))
            {
                if (selectedGenre == "Mystery")
                {
                    currentUser.SetStrategy(new MysteryGenreFilter(_productManager));
                    products = currentUser.GetStartegy().GetFilteredProducts(selectedGenre);
                    return Page();
                }
                else if(selectedGenre == "Romance")
                {
                    currentUser.SetStrategy(new RomanceGenreFilter(_productManager));
                    products = currentUser.GetStartegy().GetFilteredProducts(selectedGenre);
                    return Page();
                }
                else if (selectedGenre == "Fantasy")
                {
                    currentUser.SetStrategy(new FantasyGenreFilter(_productManager));
                    products = currentUser.GetStartegy().GetFilteredProducts(selectedGenre);
                    return Page();
                }
                else if (selectedGenre == "Horror")
                {
                    currentUser.SetStrategy(new HorrorGenreFilter(_productManager));
                    products = currentUser.GetStartegy().GetFilteredProducts(selectedGenre);
                    return Page();
                }
                else if (selectedGenre == "Biography")
                {
                    currentUser.SetStrategy(new BiographyGenreFilter(_productManager));
                    products = currentUser.GetStartegy().GetFilteredProducts(selectedGenre);
                    return Page();
                }
                else if (selectedGenre == "Adventure")
                {
                    currentUser.SetStrategy(new AdventureGenreFilter(_productManager));
                    products = currentUser.GetStartegy().GetFilteredProducts(selectedGenre);
                    return Page();
                }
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
