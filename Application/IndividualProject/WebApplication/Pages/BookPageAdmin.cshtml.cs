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
        public Product product { get; set; }
        public Book book { get; set; }

        [BindProperty]
        public BookDTO bookDTO { get; set; }    

        public void OnGet(int id)
        {
            GetBook(id);
            CheckProduct(product);  
        }
        
        public IActionResult OnPostSaveChanges(int id)
        {

            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);

            CreateEditedBookObject(bookDTO,id);

            productManager.EditProduct(book);
            return RedirectToPage("/AudioBookPageAdmin", new { id = id });
        }
        private void GetBook(int id)
        {
            ProductDBManager productDBManager = new ProductDBManager();
            ProductManager productManager = new ProductManager(productDBManager);
            product = productManager.GetProductById(id);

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
        private void CreateEditedBookObject(BookDTO bookDTO,int id)
        {
            book=new Book(bookDTO.pages,bookDTO.cover,id,bookDTO.title,
                bookDTO.author,bookDTO.description,bookDTO.availability,bookDTO.price,
                bookDTO.genre,bookDTO.quantity);
        }
    }
}
