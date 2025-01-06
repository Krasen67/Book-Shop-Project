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

    public class BookPageAdminModel : PageModel
    {
        private readonly ProductManager _productManager;

        public Product product { get; set; }
        public Book book { get; set; }

        [BindProperty]
        public BookDTO bookDTO { get; set; } 
        
        public BookPageAdminModel(ProductManager productManager)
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
            Book editedBook=CreateEditedBookObject(bookDTO,id);

            _productManager.EditProduct(editedBook);
            return RedirectToPage("/BookPageAdmin", new { id = id });
        }
        private void GetBook(int id)
        {
            product = _productManager.GetProductById(id);

            book = (Book)product;
            bookDTO = new BookDTO(book);
        }

        private IActionResult CheckProduct(Product product)
        {
            if (product == null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }
        private Book CreateEditedBookObject(BookDTO bookDTO,int id)
        {
           Book editedBook=new Book(bookDTO.pages,bookDTO.cover,id,bookDTO.title,
                bookDTO.author,bookDTO.description,bookDTO.availability,bookDTO.price,
                bookDTO.genre,bookDTO.quantity,bookDTO.imgFilePath,"Active");

            return editedBook;
        }
    }
}
