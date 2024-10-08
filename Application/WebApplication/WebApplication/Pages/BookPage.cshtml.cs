using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication.Pages
{
    public class ProductPageModel : PageModel
    {
        public Product product { get; set; }
        public Book book { get; set; }
        public AudioBook audioBook { get; set; }
        public void OnGet(int id)
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            product = productManager.GetProductById(id);


            if (product is Book)
            {
                book = (Book)product;
            }
            // If the product is an AudioBook, assign it to the AudioBook object
            else if (product is AudioBook)
            {
                audioBook = (AudioBook)product;
            }
        }
    }
}
