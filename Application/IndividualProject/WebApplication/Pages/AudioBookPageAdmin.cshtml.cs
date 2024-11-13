using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer.Managers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication.Model;

namespace WebApplication.Pages
{
    [Authorize(Roles = "Admin")]
    public class AudioBookPageAdminModel : PageModel
    {
        public Product product { get; set; }
        public AudioBook audioBook { get; set; }
        [BindProperty]
        public AudioBookDTO audioBookDTO { get; set; }

        public void OnGet(int id)
        {
            GetBook(id);
            CheckProduct(product);
        }
        public IActionResult OnPostSaveChanges(int id)
        {

            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            CreateEditedBookObject(audioBookDTO, id);

            productManager.EditProduct(audioBook);
            return RedirectToPage("/AudioBookPageAdmin", new { id = id });
        }
        private void GetBook(int id)
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);
            product = productManager.GetProductById(id);

            audioBook = (AudioBook)product;
            audioBookDTO = new AudioBookDTO(audioBook);
        }
        private IActionResult CheckProduct(Product product)
        {
            if (product == null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }
        private void CreateEditedBookObject(AudioBookDTO bookDTO, int id)
        {
            audioBook = new AudioBook(bookDTO.narrator, bookDTO.duration, id, bookDTO.title,
                bookDTO.author, bookDTO.description, bookDTO.availability, bookDTO.price,
                bookDTO.genre, bookDTO.quantity);
        }
    }
}
