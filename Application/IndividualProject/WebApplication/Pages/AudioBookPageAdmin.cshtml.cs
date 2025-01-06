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
        private readonly ProductManager _productManager;

        public Product product { get; set; }
        public AudioBook audioBook { get; set; }
        [BindProperty]
        public AudioBookDTO audioBookDTO { get; set; }

        public AudioBookPageAdminModel(ProductManager productManager)
        {
            _productManager = productManager;
        }

        public void OnGet(int id)
        {
            GetBook(id);
            CheckProduct(product);
        }
        public IActionResult OnPostSaveChanges(int id)
        {
           AudioBook editedAudiobook=CreateEditedBookObject(audioBookDTO, id);

            _productManager.EditProduct(editedAudiobook);
            return RedirectToPage("/AudioBookPageAdmin", new { id = id });
        }
        private void GetBook(int id)
        {
            product = _productManager.GetProductById(id);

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
        private AudioBook CreateEditedBookObject(AudioBookDTO bookDTO, int id)
        {
           AudioBook editedAudioBook = new AudioBook(bookDTO.narrator, bookDTO.duration, id, bookDTO.title,
                bookDTO.author, bookDTO.description, bookDTO.availability, bookDTO.price,
                bookDTO.genre, bookDTO.quantity,bookDTO.imgFilePath,"Active");

            return editedAudioBook;
        }
    }
}
