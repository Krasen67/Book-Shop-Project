using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication.Pages
{
    public class AudioBookPageModel : PageModel
    {
        public Product product { get; set; }
        public AudioBook audioBook { get; set; }
        public void OnGet(int id)
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            product = productManager.GetProductById(id);

            audioBook = (AudioBook)product;
        }
    }
}
