using EntityClassesLayer;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication.Pages
{
    public class AccessDeniedModel : PageModel
    {
        private readonly ProductManager productManager;

        public List<Product> top5Books { get; set; }
        public List<Product> top5AudioBooks { get; set; }
        public AccessDeniedModel(ProductManager productManager)
        {
            this.productManager = productManager;
            top5AudioBooks = new List<Product>();
            top5Books=new List<Product>();  
        }
        public void OnGet()
        {
            top5Books = productManager.GetTop5PopularBooks();
            top5AudioBooks = productManager.GetTop5PopularAudioBooks();
        }
    }
}
