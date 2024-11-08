using DataAccessLayer;
using EntityClassesLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication.Model;

namespace WebApplication.Pages
{
    public class BookPageAdminModel : PageModel
    {
        public Product product { get; set; }
        public Book book { get; set; }
        public Book editedBook { get; set; }

        [BindProperty]
        public BookDTO bookDTO { get; set; }    

        public void OnGet(int id)
        {
            GetBook(id);
            CheckProduct(product);  
        }
        private void GetBook(int id)
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);
            product = productManager.GetProductById(id);

            book = (Book)product;
            bookDTO = new BookDTO(book);
        }
        public void OnPostSaveChanges(int id)
        {
            GetBook(id);

            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            CreateEditedBookObject(bookDTO);

            productManager.EditProduct(editedBook);
        }

        private IActionResult CheckProduct(Product product)
        {
            if (product == null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }
        private void CreateEditedBookObject(BookDTO bookDTO)
        {
            editedBook=new Book(bookDTO.pages,bookDTO.cover,bookDTO.id,bookDTO.title,
                bookDTO.author,bookDTO.description,bookDTO.availability,bookDTO.price,
                bookDTO.genre,bookDTO.quantity);
        }
    }
}
